
int FUN_1800e4410(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4,
                 undefined1 param_5)

{
  char cVar1;
  undefined4 uVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  int iVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 local_res18;
  undefined8 local_res20;
  longlong *local_60;
  longlong local_58;
  
  iVar8 = 0;
  local_60 = (longlong *)0x0;
  local_58 = 0;
  local_res18 = param_3;
  local_res20 = param_4;
  local_60 = (longlong *)FUN_180079120(&local_60);
  cVar1 = *(char *)(local_60[1] + 0x19);
  plVar6 = (longlong *)local_60[1];
  while (cVar1 == '\0') {
    FUN_18003c700(&local_60,plVar6[2]);
    plVar3 = (longlong *)*plVar6;
    operator_delete(plVar6);
    plVar6 = plVar3;
    cVar1 = *(char *)((longlong)plVar3 + 0x19);
  }
  local_60[1] = (longlong)local_60;
  *local_60 = (longlong)local_60;
  local_60[2] = (longlong)local_60;
  local_58 = 0;
  puVar4 = *(undefined8 **)(param_1 + 8);
  cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
  local_res8 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar9 = (undefined8 *)puVar10[2];
      puVar10 = local_res8;
    }
    else {
      puVar9 = (undefined8 *)*puVar10;
    }
    local_res8 = puVar10;
    puVar10 = puVar9;
    cVar1 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((local_res8 == puVar4) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar4;
  }
  if ((local_res8 != *(undefined8 **)(param_1 + 8)) && (&local_60 != (longlong **)(local_res8 + 5)))
  {
    FUN_180070280(&local_60);
    FUN_180077c20(&local_60,local_res8 + 5,0);
  }
  plVar6 = local_60;
  if (local_58 == 0) {
    local_58 = 0;
    cVar1 = *(char *)(local_60[1] + 0x19);
    plVar6 = (longlong *)local_60[1];
    while (cVar1 == '\0') {
      FUN_18003c700(&local_60,plVar6[2]);
      plVar3 = (longlong *)*plVar6;
      operator_delete(plVar6);
      plVar6 = plVar3;
      cVar1 = *(char *)((longlong)plVar3 + 0x19);
    }
    local_60[1] = (longlong)local_60;
  }
  else {
    local_res10[0] = 0;
    plVar3 = (longlong *)*local_60;
    while (plVar3 != plVar6) {
      uVar2 = *(undefined4 *)((longlong)plVar3 + 0x1c);
      iVar8 = FUN_1800e46c0(param_1,uVar2,param_2,local_res10);
      if ((iVar8 == 0) && (local_res10[0] == 0)) {
        if ((DAT_1802b3b28 & 1) == 0) {
          DAT_1802b3b28 = DAT_1802b3b28 | 1;
          atexit((_func_5014 *)&DAT_180202e90);
        }
        FUN_1801285e0(&DAT_1802b3b2c,uVar2,local_res20,0,0,local_res18,param_5);
      }
      if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar3[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar5 + 0x19);
          plVar3 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar5 + 0x19);
            plVar3 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar1 = *(char *)(plVar3[1] + 0x19);
          plVar7 = (longlong *)plVar3[1];
          plVar5 = plVar3;
          while ((plVar3 = plVar7, cVar1 == '\0' && (plVar5 == (longlong *)plVar3[2]))) {
            cVar1 = *(char *)(plVar3[1] + 0x19);
            plVar7 = (longlong *)plVar3[1];
            plVar5 = plVar3;
          }
        }
      }
    }
    cVar1 = *(char *)(local_60[1] + 0x19);
    plVar6 = (longlong *)local_60[1];
    while (cVar1 == '\0') {
      FUN_18003c700(&local_60,plVar6[2]);
      plVar3 = (longlong *)*plVar6;
      operator_delete(plVar6);
      plVar6 = plVar3;
      cVar1 = *(char *)((longlong)plVar3 + 0x19);
    }
    local_60[1] = (longlong)local_60;
  }
  *local_60 = (longlong)local_60;
  local_60[2] = (longlong)local_60;
  local_58 = 0;
  operator_delete(local_60);
  return iVar8;
}

