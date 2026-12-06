
void FUN_180104c60(longlong param_1,void *param_2,ulonglong param_3)

{
  longlong lVar1;
  
  if (*(FILE **)(param_1 + 0x78) != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180104c8b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fwrite(param_2,1,param_3,*(FILE **)(param_1 + 0x78));
    return;
  }
  lVar1 = FUN_180106200(param_1 + 0x110,param_3 & 0xffffffff);
  memcpy((void *)(lVar1 + -1),param_2,param_3);
  *(undefined1 *)(lVar1 + -1 + param_3) = 0;
  return;
}

