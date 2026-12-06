
ulonglong FUN_1806f8810(longlong *param_1,int param_2)

{
  uint uVar1;
  int iVar2;
  ulonglong in_RAX;
  ulonglong uVar3;
  uint *puVar4;
  
  if (-1 < param_2) {
    iVar2 = (int)param_1[1] - (int)*param_1;
    if (param_2 <= iVar2) {
      *param_1 = *param_1 + (longlong)param_2;
      return CONCAT71((int7)(int3)((uint)param_2 >> 8),1);
    }
    if (*(int *)((longlong)param_1 + 0x2c) < 1) {
      param_2 = param_2 - iVar2;
      *param_1 = 0;
      param_1[1] = 0;
      puVar4 = (uint *)(param_1 + 5);
      if ((int)*(uint *)(param_1 + 6) < (int)param_1[5]) {
        puVar4 = (uint *)(param_1 + 6);
      }
      uVar1 = *puVar4;
      in_RAX = (ulonglong)uVar1;
      iVar2 = uVar1 - (int)param_1[3];
      if (param_2 <= iVar2) {
        *(int *)(param_1 + 3) = (int)param_1[3] + param_2;
                    /* WARNING: Could not recover jumptable at 0x0001806f88a4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar3 = (**(code **)(*(longlong *)param_1[2] + 0x18))((longlong *)param_1[2],param_2);
        return uVar3;
      }
      if (0 < iVar2) {
        *(uint *)(param_1 + 3) = uVar1;
        uVar3 = (**(code **)(*(longlong *)param_1[2] + 0x18))();
        return uVar3 & 0xffffffffffffff00;
      }
    }
    else {
      in_RAX = (ulonglong)iVar2;
      *param_1 = *param_1 + in_RAX;
    }
  }
  return in_RAX & 0xffffffffffffff00;
}

