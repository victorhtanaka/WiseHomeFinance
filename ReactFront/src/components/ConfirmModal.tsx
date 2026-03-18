import React from 'react';
import { Modal, Button } from 'react-bootstrap';

/**
 * Modal de confirmação reutilizável para ações destrutivas.
 *
 * Substitui o `window.confirm` nativo — que bloqueia a thread,
 * não pode ser estilizado e exibe textos em inglês (dependente do SO)
 * — por um diálogo Bootstrap integrado ao layout da aplicação.
 *
 * Parâmetros:
 *  - show:        controla a visibilidade do modal
 *  - title:       título exibido no cabeçalho
 *  - message:     mensagem de alerta no corpo
 *  - onConfirm:   callback chamado quando o usuário confirma
 *  - onCancel:    callback chamado quando o usuário cancela / fecha
 *  - confirmText: texto do botão de confirmação (padrão: "Confirmar")
 *  - isLoading:   desabilita os botões enquanto a ação está em curso
 */
interface ConfirmModalProps {
  show: boolean;
  title: string;
  message: string;
  onConfirm: () => void;
  onCancel: () => void;
  confirmText?: string;
  isLoading?: boolean;
}

const ConfirmModal: React.FC<ConfirmModalProps> = ({
  show,
  title,
  message,
  onConfirm,
  onCancel,
  confirmText = 'Confirmar',
  isLoading = false,
}) => (
  <Modal show={show} onHide={onCancel} centered>
    <Modal.Header closeButton>
      <Modal.Title>{title}</Modal.Title>
    </Modal.Header>
    <Modal.Body>{message}</Modal.Body>
    <Modal.Footer>
      <Button variant="secondary" onClick={onCancel} disabled={isLoading}>
        Cancelar
      </Button>
      <Button variant="danger" onClick={onConfirm} disabled={isLoading}>
        {isLoading ? 'Excluindo…' : confirmText}
      </Button>
    </Modal.Footer>
  </Modal>
);

export default ConfirmModal;
