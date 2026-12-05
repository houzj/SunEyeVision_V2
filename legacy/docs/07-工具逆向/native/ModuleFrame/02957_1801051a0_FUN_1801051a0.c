
void FUN_1801051a0(longlong param_1,longlong param_2,undefined8 param_3)

{
  longlong lVar1;
  
  if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
    lVar1 = FUN_180106200(param_1 + 0x110,1);
    *(undefined2 *)(lVar1 + -1) = 0x20;
  }
  else {
    fputc(0x20,*(FILE **)(param_1 + 0x78));
  }
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (*(char *)(param_2 + lVar1) != '\0');
  FUN_180104c60(param_1,param_2);
  if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
    lVar1 = FUN_180106200(param_1 + 0x110,2);
    *(undefined2 *)(lVar1 + -1) = DAT_18022fe54;
    *(undefined1 *)(lVar1 + 1) = 0;
  }
  else {
    fwrite(&DAT_18022fe54,1,2,*(FILE **)(param_1 + 0x78));
  }
  FUN_180104dc0(param_1,param_3,0);
  if (*(FILE **)(param_1 + 0x78) != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180105271. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fputc(0x22,*(FILE **)(param_1 + 0x78));
    return;
  }
  lVar1 = FUN_180106200(param_1 + 0x110,1);
  *(undefined2 *)(lVar1 + -1) = 0x22;
  return;
}

