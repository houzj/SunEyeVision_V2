
undefined8 * FUN_180017200(ulonglong *param_1,undefined8 *param_2,uint param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  int iVar4;
  byte bVar5;
  
  *(undefined4 *)param_2 = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  uVar2 = *param_1;
  if ((uVar2 & 0x8000000000000000) == 0) {
    if ((param_3 < 0x10) &&
       (bVar5 = (char)param_3 * '\x04',
       iVar4 = (int)((0xfL << (bVar5 & 0x3f) & uVar2) >> (bVar5 & 0x3f)),
       *(int *)(param_2 + 2) = iVar4, iVar4 != 0)) {
      puVar1 = (undefined8 *)(param_1[1] + (ulonglong)param_3 * 0x10);
      uVar3 = puVar1[1];
      *param_2 = *puVar1;
      param_2[1] = uVar3;
    }
  }
  else if (param_3 < (uint)uVar2) {
    uVar2 = param_1[1];
    puVar1 = (undefined8 *)(uVar2 + (ulonglong)param_3 * 0x18);
    uVar3 = puVar1[1];
    *param_2 = *puVar1;
    param_2[1] = uVar3;
    param_2[2] = *(undefined8 *)(uVar2 + 0x10 + (ulonglong)param_3 * 0x18);
    return param_2;
  }
  return param_2;
}

