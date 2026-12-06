
void FUN_1801055d0(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  
  if ((char)param_1[1] != '\0') {
    *(undefined1 *)(param_1 + 1) = 0;
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar1 = FUN_180106200(param_1 + 0x22,1);
      *(undefined2 *)(lVar1 + -1) = 0x3e;
    }
    else {
      fputc(0x3e,(FILE *)param_1[0xf]);
    }
  }
  if (((*(int *)((longlong)param_1 + 0x84) < 0) && ((char)param_1[0xe] == '\0')) &&
     (*(char *)((longlong)param_1 + 0x89) == '\0')) {
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar1 = FUN_180106200(param_1 + 0x22,1);
      *(undefined2 *)(lVar1 + -1) = 10;
    }
    else {
      fputc(10,(FILE *)param_1[0xf]);
    }
    (**(code **)(*param_1 + 0x58))(param_1,(int)param_1[0x10]);
  }
  *(undefined1 *)(param_1 + 0xe) = 0;
  if ((FILE *)param_1[0xf] == (FILE *)0x0) {
    lVar1 = FUN_180106200(param_1 + 0x22,4);
    *(undefined4 *)(lVar1 + -1) = DAT_18022fb3c;
    *(undefined1 *)(lVar1 + 3) = 0;
  }
  else {
    fwrite(&DAT_18022fb3c,1,4,(FILE *)param_1[0xf]);
  }
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (*(char *)(param_2 + lVar1) != '\0');
  FUN_180104c60(param_1,param_2);
  if ((FILE *)param_1[0xf] != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0001801056ea. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fwrite(&DAT_18022fb98,1,3,(FILE *)param_1[0xf]);
    return;
  }
  lVar1 = FUN_180106200(param_1 + 0x22,3);
  *(undefined2 *)(lVar1 + -1) = DAT_18022fb98;
  *(undefined1 *)(lVar1 + 1) = DAT_18022fb9a;
  *(undefined1 *)(lVar1 + 2) = 0;
  return;
}

