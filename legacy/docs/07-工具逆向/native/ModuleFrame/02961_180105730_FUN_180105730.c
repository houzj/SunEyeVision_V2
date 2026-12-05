
void FUN_180105730(longlong *param_1,longlong param_2)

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
    lVar1 = FUN_180106200(param_1 + 0x22,2);
    *(undefined2 *)(lVar1 + -1) = DAT_18022fb44;
    *(undefined1 *)(lVar1 + 1) = 0;
  }
  else {
    fwrite(&DAT_18022fb44,1,2,(FILE *)param_1[0xf]);
  }
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (*(char *)(param_2 + lVar1) != '\0');
  FUN_180104c60(param_1,param_2);
  if ((FILE *)param_1[0xf] != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00018010584c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fwrite(&DAT_18022fb94,1,2,(FILE *)param_1[0xf]);
    return;
  }
  lVar1 = FUN_180106200(param_1 + 0x22,2);
  *(undefined2 *)(lVar1 + -1) = DAT_18022fb94;
  *(undefined1 *)(lVar1 + 1) = 0;
  return;
}

