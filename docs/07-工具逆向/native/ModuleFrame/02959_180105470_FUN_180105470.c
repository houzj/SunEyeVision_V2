
void FUN_180105470(longlong param_1,longlong param_2,char param_3)

{
  longlong lVar1;
  
  *(int *)(param_1 + 0x84) = *(int *)(param_1 + 0x80) + -1;
  if (*(char *)(param_1 + 8) != '\0') {
    *(undefined1 *)(param_1 + 8) = 0;
    if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
      lVar1 = FUN_180106200(param_1 + 0x110,1);
      *(undefined2 *)(lVar1 + -1) = 0x3e;
    }
    else {
      fputc(0x3e,*(FILE **)(param_1 + 0x78));
    }
  }
  if (param_3 != '\0') {
    if (*(FILE **)(param_1 + 0x78) == (FILE *)0x0) {
      lVar1 = FUN_180106200(param_1 + 0x110,9);
      *(undefined8 *)(lVar1 + -1) = DAT_18022fb50;
      *(undefined1 *)(lVar1 + 7) = DAT_18022fb58;
      *(undefined1 *)(lVar1 + 8) = 0;
    }
    else {
      fwrite(&DAT_18022fb50,1,9,*(FILE **)(param_1 + 0x78));
    }
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (*(char *)(param_2 + lVar1) != '\0');
    FUN_180104c60(param_1,param_2);
    if (*(FILE **)(param_1 + 0x78) != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00018010556d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      fwrite(&DAT_18022fb7c,1,3,*(FILE **)(param_1 + 0x78));
      return;
    }
    lVar1 = FUN_180106200(param_1 + 0x110,3);
    *(undefined2 *)(lVar1 + -1) = DAT_18022fb7c;
    *(undefined1 *)(lVar1 + 1) = DAT_18022fb7e;
    *(undefined1 *)(lVar1 + 2) = 0;
    return;
  }
  FUN_180104dc0(param_1,param_2,1);
  return;
}

