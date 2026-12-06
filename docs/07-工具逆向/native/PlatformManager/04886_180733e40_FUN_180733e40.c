
void FUN_180733e40(longlong *param_1,int param_2,undefined1 param_3,undefined8 param_4,
                  longlong *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined8 *puStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  int aiStack_40 [2];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 uStack_28;
  
  puStack_58 = (undefined8 *)((ulonglong)puStack_58 & 0xffffffff00000000);
  if (param_5 == (longlong *)0x0) {
    puVar2 = (undefined8 *)*param_1;
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    puStack_58 = puVar2;
    puVar7 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)(puVar7 + 4) < param_2) {
        puVar3 = (undefined8 *)puVar7[2];
        puVar7 = puStack_58;
      }
      else {
        puVar3 = (undefined8 *)*puVar7;
      }
      puStack_58 = puVar7;
      puVar7 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((puStack_58 == puVar2) || (param_2 < *(int *)(puStack_58 + 4))) {
      puStack_58 = puVar2;
    }
    if (puStack_58 == puVar2) {
      return;
    }
    FUN_18072ff40(puStack_58 + 5);
    return;
  }
  lVar4 = (**(code **)(*param_5 + 0x20))(param_5);
  puStack_58 = (undefined8 *)0x0;
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_38 = 0;
  uStack_34 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  aiStack_40[0] = param_2;
  lVar5 = FUN_18072e5c0(param_1,aiStack_40);
  FUN_18072e8c0(param_1,&puStack_58,0,lVar5 + 0x20,lVar5);
  puVar2 = puStack_58;
  puStack_58[7] = param_4;
  if ((char)uStack_50 == '\0') {
    if ((*(byte *)((longlong)puStack_58 + 0x32) & 0xf0) != 0) {
      (**(code **)(*(longlong *)puStack_58[5] + 0x20))((longlong *)puStack_58[5],param_5);
      goto code_r0x000180733fc0;
    }
    if ((param_1[2] == 0) && (puVar7 = (undefined8 *)puStack_58[5], puVar7 != (undefined8 *)0x0)) {
      (**(code **)*puVar7)(puVar7,1);
    }
  }
  else {
    *(byte *)((longlong)puStack_58 + 0x32) = *(byte *)((longlong)puStack_58 + 0x32) & 0xf;
    *(undefined1 *)(puStack_58 + 6) = param_3;
    *(undefined1 *)((longlong)puStack_58 + 0x31) = 0;
  }
  if (lVar4 == param_1[2]) {
    puVar2[5] = param_5;
  }
  else if (lVar4 == 0) {
    puVar2[5] = param_5;
    func_0x0001806f5770(param_1[2],param_5);
  }
  else {
    plVar6 = (longlong *)(**(code **)(*param_5 + 0x10))(param_5);
    puVar2[5] = plVar6;
    (**(code **)(*plVar6 + 0x48))(plVar6,param_5);
  }
code_r0x000180733fc0:
  *(byte *)((longlong)puVar2 + 0x32) = *(byte *)((longlong)puVar2 + 0x32) & 0xf0;
  return;
}

