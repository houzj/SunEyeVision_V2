
undefined8 FUN_18003f670(char *param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong local_res8;
  longlong local_28;
  undefined8 uStack_20;
  
  if (*param_1 == '\0') {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,2,"[%s@%d] Stop thread: already stopped","CConcurrentWorkThread::Stop",
                    0x51);
      return 1;
    }
  }
  else {
    local_28 = *(longlong *)(param_1 + 8);
    uStack_20 = *(undefined8 *)(param_1 + 0x10);
    local_res8 = FUN_1801e4340(&local_28);
    if (local_res8 == 0) {
      local_res8 = *(longlong *)(param_1 + 0x18);
    }
    else {
      *(longlong *)(param_1 + 0x18) = local_res8;
    }
    lVar4 = FUN_18008ecc0();
    iVar2 = _Mtx_lock(lVar4 + 0x10);
    if (iVar2 != 0) {
      std::_Throw_C_error(iVar2);
    }
    FUN_1800b4b30(lVar4,&local_res8);
    iVar2 = _Mtx_unlock(lVar4 + 0x10);
    if (iVar2 != 0) {
      std::_Throw_C_error(iVar2);
    }
    lVar4 = *(longlong *)(param_1 + 8);
    uVar3 = *(undefined8 *)(param_1 + 0x10);
    if (((lVar4 != 0) &&
        (local_28 = lVar4, uStack_20 = uVar3, iVar2 = FUN_1801e47a0(&local_28,0), iVar2 != 3)) &&
       (local_28 = lVar4, uStack_20 = uVar3, iVar2 = FUN_1801e4350(&local_28,0), iVar2 != 0)) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return 1;
      }
      local_28 = *(longlong *)(param_1 + 8);
      uStack_20 = *(undefined8 *)(param_1 + 0x10);
      lVar4 = FUN_1801e4340(&local_28);
      if (lVar4 == 0) {
        lVar4 = *(longlong *)(param_1 + 0x18);
      }
      else {
        *(longlong *)(param_1 + 0x18) = lVar4;
      }
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] Wait for thread[tid=%d] quit failed, return code: %d",
                    "CConcurrentWorkThread::Stop",0x5b,lVar4,iVar2);
      return 1;
    }
    *param_1 = '\0';
  }
  return 1;
}

