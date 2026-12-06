
void FUN_180197420(longlong param_1,longlong param_2,longlong param_3)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  longlong lVar7;
  ulonglong uVar8;
  
  if (*(int *)(*(int *)(param_1 + 0x2c) + param_2 +
              (longlong)
              (int)((param_3 - *(longlong *)(*(longlong *)(param_3 + 0x10) + 0x40)) / 0x30) * 4) ==
      0) {
    return;
  }
  lVar3 = FUN_180183840(*(undefined8 *)(param_1 + 8));
  iVar1 = *(int *)(param_1 + 0x38);
  lVar7 = (longlong)iVar1;
  if (iVar1 != -1) {
    if (*(int *)(param_1 + 0x30) == -1) {
      if ((*(byte *)(lVar7 + param_2) & 1) == 0) {
        uVar8 = *(ulonglong *)(lVar7 + param_2) & 0xfffffffffffffffe;
      }
      else {
        uVar8 = *(ulonglong *)((*(ulonglong *)(lVar7 + param_2) & 0xfffffffffffffffe) + 8);
      }
    }
    else {
      uVar8 = *(ulonglong *)(lVar7 + param_2);
    }
    if (uVar8 != 0) goto LAB_180197567;
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar3 + 0x3c) * 4) == 9) {
    puVar5 = (undefined8 *)FUN_1801949f0(param_1,lVar3);
    uVar2 = *puVar5;
    if (iVar1 == -1) {
      uVar8 = 0;
    }
    else if (*(int *)(param_1 + 0x30) == -1) {
      if ((*(byte *)(lVar7 + param_2) & 1) == 0) {
        uVar8 = *(ulonglong *)(lVar7 + param_2) & 0xfffffffffffffffe;
      }
      else {
        uVar8 = *(ulonglong *)((*(ulonglong *)(lVar7 + param_2) & 0xfffffffffffffffe) + 8);
      }
    }
    else {
      uVar8 = *(ulonglong *)(lVar7 + param_2);
    }
    uVar6 = FUN_180194d30(param_1,param_2,lVar3);
    FUN_1801977b0(uVar6,uVar2,uVar8);
  }
  else if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar3 + 0x3c) * 4) == 10) {
    plVar4 = (longlong *)FUN_180194e30(param_1,param_2,lVar3);
    puVar5 = (undefined8 *)*plVar4;
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
LAB_180197567:
  *(undefined4 *)
   (*(int *)(param_1 + 0x2c) + param_2 +
   (longlong)(int)((param_3 - *(longlong *)(*(longlong *)(param_3 + 0x10) + 0x40)) / 0x30) * 4) = 0;
  return;
}

