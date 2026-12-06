
void FUN_1800810b0(longlong param_1)

{
  char cVar1;
  int iVar2;
  BOOL BVar3;
  undefined8 uVar4;
  
  iVar2 = _Mtx_lock();
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  if (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30)) {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,0,"[%s@%d] Set signal to adjust task","CDelayQueue::AdjustTask",0x129);
    }
    BVar3 = SetEvent(*(HANDLE *)(param_1 + 0x100));
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  iVar2 = _Mtx_unlock(param_1);
  if (iVar2 != 0) {
                    /* WARNING: Could not recover jumptable at 0x000180081140. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    std::_Throw_C_error(iVar2);
    return;
  }
  return;
}

