
undefined8 FUN_18009a260(longlong param_1,undefined4 param_2,undefined4 param_3,byte param_4)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  char *pcVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  char *local_res8;
  undefined4 local_res18 [4];
  undefined4 uVar7;
  
  cVar2 = *(char *)(param_1 + 0x10);
  if ((param_4 & cVar2 == '\0') != 0) {
    return 0;
  }
  plVar1 = (longlong *)(param_1 + 0x18);
  local_res18[0] = param_3;
  FUN_18009ac40(plVar1,&local_res8,local_res18);
  if (local_res8 == (char *)*plVar1) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 == '\0') {
      return 1;
    }
    uVar5 = FUN_18001db50();
    pcVar4 = "[%s@%d] Module %d set module %d lock";
    uVar6 = 4;
    uVar7 = 0x5d6;
  }
  else if (param_4 == 0) {
    pcVar4 = (char *)FUN_18009aab0(plVar1,local_res18);
    if (pcVar4[1] == '\0') {
      return 1;
    }
    if (*pcVar4 != '\0') {
      FUN_18009a420();
    }
    FUN_1800069c0(*(longlong *)(pcVar4 + 0x18) + 0x38);
    pcVar4[1] = '\0';
    iVar3 = _Mtx_unlock(*(undefined8 *)(pcVar4 + 8));
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 == '\0') {
      return 1;
    }
    uVar5 = FUN_18001db50();
    pcVar4 = "[%s@%d] Module %d unlock global var %d";
    uVar6 = 1;
    uVar7 = 0x5d0;
  }
  else {
    if (cVar2 == '\0') {
      return 0;
    }
    pcVar4 = (char *)FUN_18009aab0(plVar1,local_res18);
    if (*pcVar4 == '\0') {
      return 0;
    }
    iVar3 = _Mtx_lock(*(undefined8 *)(pcVar4 + 8));
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    pcVar4[1] = '\x01';
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 == '\0') {
      return 1;
    }
    uVar5 = FUN_18001db50();
    pcVar4 = "[%s@%d] Module %d lock global var %d";
    uVar6 = 1;
    uVar7 = 0x5b7;
  }
  FUN_180015b40(uVar5,uVar6,pcVar4,"CGlobalVarBindingHandler::SetGlobalVarLockStatus",uVar7,param_2,
                local_res18[0]);
  return 1;
}

