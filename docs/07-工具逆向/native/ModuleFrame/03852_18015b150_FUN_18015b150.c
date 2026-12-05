
void FUN_18015b150(longlong param_1)

{
  char cVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  
  iVar2 = _Mtx_lock(param_1 + 0x130);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  *(int *)(param_1 + 0x128) = *(int *)(param_1 + 0x128) + 1;
  iVar2 = _Mtx_lock(param_1 + 0x10);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  iVar2 = *(int *)(param_1 + 0x54);
  iVar3 = _Mtx_unlock(param_1 + 0x10);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  iVar3 = *(int *)(param_1 + 300) + 0x10 + *(int *)(param_1 + 0x128);
  cVar1 = FUN_18001dbc0(1);
  if (iVar2 < iVar3) {
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,1,
                    "[%s@%d] Current procedure num is %d, group num is %d, resize thread pool worker num to %d"
                    ,"CVmThreadPool::NotifyAddProcedureEvent",0x6c,*(undefined4 *)(param_1 + 0x128),
                    *(undefined4 *)(param_1 + 300),iVar3);
    }
    FUN_1800fc600(param_1 + 8,iVar3);
  }
  else if (cVar1 != '\0') {
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,1,
                  "[%s@%d] Thread pool worker num sufficient, procudure num is %d, group num is %d, worker num is %d"
                  ,"CVmThreadPool::NotifyAddProcedureEvent",0x71,*(undefined4 *)(param_1 + 0x128),
                  *(undefined4 *)(param_1 + 300),iVar2);
  }
  iVar2 = _Mtx_unlock(param_1 + 0x130);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  return;
}

