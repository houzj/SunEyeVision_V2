
void FUN_1806eba30(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 *puVar1;
  char cVar2;
  int *piVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined4 uVar6;
  
  uVar6 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768a18,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768a18,&UNK_1807689c8,uVar6);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
    case 1:
    case 8:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 2:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 3:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 4:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 5:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 6:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 7:
      piVar3 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
      *piVar3 = *piVar3 + -1;
      return;
    case 9:
      goto code_r0x0001806ebb7b;
    case 10:
      cVar2 = func_0x0001806e3890(param_3);
      if (cVar2 != '\0') {
        uVar4 = func_0x0001806e6830(param_1,param_2,param_3);
        lVar5 = FUN_1806fcda0(uVar4);
        *(int *)(lVar5 + 8) = *(int *)(lVar5 + 8) + -1;
                    /* WARNING: Could not recover jumptable at 0x0001807330f3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(**(longlong **)
                       (*(longlong *)(lVar5 + 0x10) + 8 + (longlong)*(int *)(lVar5 + 8) * 8) + 0x30)
        )();
        return;
      }
      uVar4 = func_0x0001806e6830(param_1,param_2,param_3);
      FUN_1807330d0(uVar4);
    default:
      return;
    }
  }
  FUN_180733100(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
  return;
code_r0x0001806ebb7b:
  lVar5 = func_0x0001806e6830(param_1,param_2);
  *(int *)(lVar5 + 8) = *(int *)(lVar5 + 8) + -1;
  puVar1 = *(undefined8 **)(*(longlong *)(lVar5 + 0x10) + 8 + (longlong)*(int *)(lVar5 + 8) * 8);
  puVar1[2] = 0;
  if ((ulonglong)puVar1[3] < 0x10) {
    *(undefined1 *)puVar1 = 0;
    return;
  }
  *(undefined1 *)*puVar1 = 0;
  return;
}

