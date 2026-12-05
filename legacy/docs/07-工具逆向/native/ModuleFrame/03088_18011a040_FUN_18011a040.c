
void FUN_18011a040(longlong param_1,int param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  undefined8 *local_res20;
  
  puVar3 = *(undefined8 **)(param_1 + 0xf0);
  cVar1 = *(char *)((longlong)puVar3[1] + 0x19);
  local_res8 = puVar3;
  puVar9 = (undefined8 *)puVar3[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar9 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar9[2];
      puVar9 = local_res8;
    }
    else {
      puVar6 = (undefined8 *)*puVar9;
    }
    local_res8 = puVar9;
    puVar9 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((local_res8 == puVar3) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar3;
  }
  if (local_res8 != puVar3) {
    puVar3 = *(undefined8 **)local_res8[5];
    local_res10[0] = param_2;
    for (puVar9 = (undefined8 *)*puVar3; puVar9 != puVar3; puVar9 = (undefined8 *)*puVar9) {
      puVar6 = *(undefined8 **)(param_1 + 0x10);
      uVar5 = (ulonglong)local_res8 >> 0x20;
      local_res8 = (undefined8 *)CONCAT44((int)uVar5,10999);
      cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
      puVar11 = puVar6;
      puVar10 = (undefined8 *)puVar6[1];
      while (cVar1 == '\0') {
        if (*(int *)(puVar10 + 4) < 10999) {
          puVar7 = (undefined8 *)puVar10[2];
          puVar10 = puVar11;
        }
        else {
          puVar7 = (undefined8 *)*puVar10;
        }
        puVar11 = puVar10;
        puVar10 = puVar7;
        cVar1 = *(char *)((longlong)puVar7 + 0x19);
      }
      if ((puVar11 == puVar6) || (10999 < *(int *)(puVar11 + 4))) {
        local_res18 = &local_res8;
        lVar8 = FUN_18009f6e0(param_1 + 0x10);
        FUN_18009f760(param_1 + 0x10,&local_res20,puVar11,lVar8 + 0x20,lVar8);
        puVar11 = local_res20;
      }
      FUN_18006ded0(puVar11 + 5,(longlong)puVar9 + 0x14);
      FUN_180085560(param_1 + 0x40,(longlong)puVar9 + 0x14);
      plVar12 = *(longlong **)(param_1 + 0x100);
      uVar2 = *(undefined4 *)((longlong)puVar9 + 0x14);
      if (plVar12 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar4 = (longlong *)*plVar12;
          if (plVar4 != (longlong *)0x0) {
            (**(code **)(*plVar4 + 0x18))(plVar4,uVar2);
          }
          plVar12 = plVar12 + 1;
        } while (plVar12 != *(longlong **)(param_1 + 0x108));
      }
      plVar12 = *(longlong **)(param_1 + 0x100);
      uVar2 = *(undefined4 *)((longlong)puVar9 + 0x14);
      if (plVar12 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar4 = (longlong *)*plVar12;
          if (plVar4 != (longlong *)0x0) {
            (**(code **)(*plVar4 + 0x28))(plVar4,uVar2);
          }
          plVar12 = plVar12 + 1;
        } while (plVar12 != *(longlong **)(param_1 + 0x108));
      }
    }
    FUN_180085560((longlong *)(param_1 + 0xf0),local_res10);
  }
  return;
}

