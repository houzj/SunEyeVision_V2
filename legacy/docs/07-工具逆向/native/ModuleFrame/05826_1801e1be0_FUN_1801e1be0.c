
void FUN_1801e1be0(longlong *param_1,int param_2,undefined1 param_3,undefined8 param_4,
                  longlong *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined8 *local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  int local_40 [2];
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 local_28;
  
  local_58 = (undefined8 *)((ulonglong)local_58 & 0xffffffff00000000);
  if (param_5 == (longlong *)0x0) {
    puVar2 = (undefined8 *)*param_1;
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    local_58 = puVar2;
    puVar7 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)(puVar7 + 4) < param_2) {
        puVar3 = (undefined8 *)puVar7[2];
        puVar7 = local_58;
      }
      else {
        puVar3 = (undefined8 *)*puVar7;
      }
      local_58 = puVar7;
      puVar7 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((local_58 == puVar2) || (param_2 < *(int *)(local_58 + 4))) {
      local_58 = puVar2;
    }
    if (local_58 == puVar2) {
      return;
    }
    FUN_1801ddce0(local_58 + 5);
    return;
  }
  lVar4 = (**(code **)(*param_5 + 0x20))(param_5);
  local_58 = (undefined8 *)0x0;
  uStack_50 = 0;
  local_48 = 0;
  local_38 = 0;
  uStack_34 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  local_28 = 0;
  local_40[0] = param_2;
  lVar5 = FUN_1801dc3c0(param_1,local_40);
  FUN_1801dc6c0(param_1,&local_58,0,lVar5 + 0x20,lVar5);
  puVar2 = local_58;
  local_58[7] = param_4;
  if ((char)uStack_50 == '\0') {
    if ((*(byte *)((longlong)local_58 + 0x32) & 0xf0) != 0) {
      (**(code **)(*(longlong *)local_58[5] + 0x20))((longlong *)local_58[5],param_5);
      goto LAB_1801e1d60;
    }
    if ((param_1[2] == 0) && (puVar7 = (undefined8 *)local_58[5], puVar7 != (undefined8 *)0x0)) {
      (**(code **)*puVar7)(puVar7,1);
    }
  }
  else {
    *(byte *)((longlong)local_58 + 0x32) = *(byte *)((longlong)local_58 + 0x32) & 0xf;
    *(undefined1 *)(local_58 + 6) = param_3;
    *(undefined1 *)((longlong)local_58 + 0x31) = 0;
  }
  if (lVar4 == param_1[2]) {
    puVar2[5] = param_5;
  }
  else if (lVar4 == 0) {
    puVar2[5] = param_5;
    FUN_1801a3ef0(param_1[2],param_5);
  }
  else {
    plVar6 = (longlong *)(**(code **)(*param_5 + 0x10))(param_5);
    puVar2[5] = plVar6;
    (**(code **)(*plVar6 + 0x48))(plVar6,param_5);
  }
LAB_1801e1d60:
  *(byte *)((longlong)puVar2 + 0x32) = *(byte *)((longlong)puVar2 + 0x32) & 0xf0;
  return;
}

