
/* WARNING: Possible PIC construction at 0x000180652354: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x000180652359) */

void FUN_1806522f0(uint *param_1,undefined8 param_2,uint param_3)

{
  uint uVar1;
  uint uVar2;
  
  uVar2 = *param_1;
  uVar1 = uVar2 + param_3 & 0x1fffffff;
  *param_1 = uVar1;
  if (uVar1 < uVar2) {
    param_1[1] = param_1[1] + 1;
  }
  param_1[1] = param_1[1] + (param_3 >> 0x1d);
  uVar2 = uVar2 & 0x3f;
  if (uVar2 == 0) {
    if (0x3f < param_3) {
      param_2 = FUN_180651820(param_1,param_2,param_3 & 0xffffffc0);
      param_3 = param_3 & 0x3f;
    }
    param_1 = param_1 + 6;
  }
  else {
    uVar1 = 0x40 - uVar2;
    param_1 = (uint *)((longlong)param_1 + (ulonglong)uVar2 + 0x18);
    if (uVar1 <= param_3) goto code_r0x000180746604;
  }
  uVar1 = param_3;
code_r0x000180746604:
                    /* WARNING: Could not recover jumptable at 0x000180746604. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memcpy(param_1,param_2,uVar1);
  return;
}

