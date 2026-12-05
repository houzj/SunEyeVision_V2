
void FUN_18015b630(longlong param_1)

{
  char cVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  int iVar5;
  
  iVar2 = _Mtx_lock(param_1 + 0x130);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  *(int *)(param_1 + 0x124) = *(int *)(param_1 + 0x124) + 1;
  iVar5 = *(int *)(param_1 + 0x124) + 0x20;
  iVar2 = _Mtx_lock(param_1 + 0x10);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  iVar2 = *(int *)(param_1 + 0x54);
  iVar3 = _Mtx_unlock(param_1 + 0x10);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  if (iVar2 < iVar5) {
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,1,
                    "[%s@%d] Resize normal pool thread number to %d, longRunNum=%d, workerNum=%d",
                    "CVmThreadPool::OnLongRunBegin",199,iVar5,*(undefined4 *)(param_1 + 0x124),iVar2
                   );
    }
    FUN_1800fc600(param_1 + 8,iVar5);
  }
  iVar2 = _Mtx_unlock(param_1 + 0x130);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  return;
}

