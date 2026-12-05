
undefined8
FUN_180112290(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4,undefined8 param_5)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *local_18;
  
  cVar2 = FUN_180108eb0();
  if (cVar2 == '\0') {
    uVar3 = 0xe0000316;
  }
  else {
    FUN_180070280(param_3);
    FUN_180070280(param_4);
    FUN_180070280(param_5);
    puVar1 = *(undefined8 **)(param_1 + 0x10);
    cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
    local_18 = puVar1;
    puVar5 = (undefined8 *)puVar1[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar5 + 4) < param_2) {
        puVar4 = (undefined8 *)puVar5[2];
        puVar5 = local_18;
      }
      else {
        puVar4 = (undefined8 *)*puVar5;
      }
      local_18 = puVar5;
      puVar5 = puVar4;
      cVar2 = *(char *)((longlong)puVar4 + 0x19);
    }
    if ((local_18 == puVar1) || (param_2 < *(int *)(local_18 + 4))) {
      local_18 = puVar1;
    }
    if (local_18 == *(undefined8 **)(param_1 + 0x10)) {
      cVar2 = FUN_18001dbc0(1);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,1,"[%s@%d] Procedure does not have any module, id=%d",
                      "CTopoDataMgr::GetNodeListInProcedure",0x6f9,param_2);
      }
    }
    else {
      FUN_180071840(param_3,*(undefined8 *)local_18[5],(undefined8 *)local_18[5]);
    }
    puVar1 = *(undefined8 **)(param_1 + 0x20);
    cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
    local_18 = puVar1;
    puVar5 = (undefined8 *)puVar1[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar5 + 4) < param_2) {
        puVar4 = (undefined8 *)puVar5[2];
        puVar5 = local_18;
      }
      else {
        puVar4 = (undefined8 *)*puVar5;
      }
      local_18 = puVar5;
      puVar5 = puVar4;
      cVar2 = *(char *)((longlong)puVar4 + 0x19);
    }
    if ((local_18 == puVar1) || (param_2 < *(int *)(local_18 + 4))) {
      local_18 = puVar1;
    }
    if (local_18 == *(undefined8 **)(param_1 + 0x20)) {
      cVar2 = FUN_18001dbc0(1);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,1,"[%s@%d] Procedure does not have any loop, id=%d",
                      "CTopoDataMgr::GetNodeListInProcedure",0x705,param_2);
      }
    }
    else {
      FUN_180071840(param_4,*(undefined8 *)local_18[5],(undefined8 *)local_18[5]);
    }
    puVar1 = *(undefined8 **)(param_1 + 0x30);
    cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
    local_18 = puVar1;
    puVar5 = (undefined8 *)puVar1[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar5 + 4) < param_2) {
        puVar4 = (undefined8 *)puVar5[2];
        puVar5 = local_18;
      }
      else {
        puVar4 = (undefined8 *)*puVar5;
      }
      local_18 = puVar5;
      puVar5 = puVar4;
      cVar2 = *(char *)((longlong)puVar4 + 0x19);
    }
    if ((local_18 == puVar1) || (param_2 < *(int *)(local_18 + 4))) {
      local_18 = puVar1;
    }
    if (local_18 == *(undefined8 **)(param_1 + 0x30)) {
      cVar2 = FUN_18001dbc0(1);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,1,"[%s@%d] Procedure does not have any group, id=%d",
                      "CTopoDataMgr::GetNodeListInProcedure",0x711,param_2);
      }
    }
    else {
      FUN_180071840(param_5,*(undefined8 *)local_18[5],(undefined8 *)local_18[5]);
    }
    uVar3 = 0;
  }
  return uVar3;
}

