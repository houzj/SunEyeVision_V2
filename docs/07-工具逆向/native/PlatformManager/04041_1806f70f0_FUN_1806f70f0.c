
void FUN_1806f70f0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  byte *pbVar2;
  byte *pbVar3;
  char cVar4;
  byte bVar5;
  ulonglong uVar6;
  int iVar7;
  undefined8 unaff_RBX;
  uint uVar8;
  longlong *plVar9;
  undefined8 uStackX_8;
  ulonglong in_stack_ffffffffffffffe8;
  
  plVar9 = *(longlong **)(param_1 + 8);
  uVar6 = plVar9[2];
  uVar8 = (uint)uVar6;
  if (*(int *)(param_2 + 2) < 5) {
    FUN_1806f8c00(param_2,uVar6 & 0xffffffff,param_3,param_4,
                  in_stack_ffffffffffffffe8 & 0xffffffff00000000);
  }
  else {
    pbVar2 = (byte *)param_2[1];
    pbVar3 = pbVar2;
    while (bVar5 = (byte)uVar6, 0x7f < uVar8) {
      uVar6 = uVar6 >> 7 & 0x1ffffff;
      *pbVar3 = bVar5 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar8 = (uint)uVar6;
    }
    *pbVar3 = bVar5;
    iVar7 = ((int)pbVar3 - (int)pbVar2) + 1;
    param_2[1] = param_2[1] + (longlong)iVar7;
    *(int *)(param_2 + 2) = *(int *)(param_2 + 2) - iVar7;
  }
  puVar1 = (ulonglong *)(plVar9 + 2);
  if (0xf < (ulonglong)plVar9[3]) {
    plVar9 = (longlong *)*plVar9;
  }
  uVar6 = *puVar1 & 0xffffffff;
  uVar8 = (uint)*puVar1;
  if ((*(char *)((longlong)param_2 + 0x19) != '\0') &&
     (uStackX_8 = unaff_RBX, *(int *)(param_2 + 2) <= (int)uVar8)) {
    if (0 < *(int *)(param_2 + 2)) {
      (**(code **)(*(longlong *)*param_2 + 0x10))();
      *(int *)((longlong)param_2 + 0x14) =
           *(int *)((longlong)param_2 + 0x14) - *(int *)(param_2 + 2);
      *(undefined4 *)(param_2 + 2) = 0;
      param_2[1] = 0;
    }
    *(int *)((longlong)param_2 + 0x14) = *(int *)((longlong)param_2 + 0x14) + uVar8;
    cVar4 = (**(code **)(*(longlong *)*param_2 + 0x20))((longlong *)*param_2,plVar9,uVar6);
    *(byte *)(param_2 + 3) = *(byte *)(param_2 + 3) | cVar4 == '\0';
    return;
  }
  iVar7 = *(int *)(param_2 + 2);
  if (iVar7 < (int)uVar8) {
    do {
      func_0x000180746604(param_2[1],plVar9,(longlong)iVar7);
      uVar8 = (int)uVar6 - *(int *)(param_2 + 2);
      uVar6 = (ulonglong)uVar8;
      plVar9 = (longlong *)((longlong)plVar9 + (longlong)*(int *)(param_2 + 2));
      cVar4 = (**(code **)(*(longlong *)*param_2 + 8))((longlong *)*param_2,&uStackX_8,param_2 + 2);
      if (cVar4 == '\0') {
        *(undefined1 *)(param_2 + 3) = 1;
        param_2[1] = 0;
        *(undefined4 *)(param_2 + 2) = 0;
        return;
      }
      param_2[1] = uStackX_8;
      iVar7 = *(int *)(param_2 + 2);
      *(int *)((longlong)param_2 + 0x14) = *(int *)((longlong)param_2 + 0x14) + iVar7;
    } while (iVar7 < (int)uVar8);
  }
  func_0x000180746604(param_2[1],plVar9,(longlong)(int)uVar8);
  param_2[1] = param_2[1] + (longlong)(int)uVar8;
  *(uint *)(param_2 + 2) = *(int *)(param_2 + 2) - uVar8;
  return;
}

