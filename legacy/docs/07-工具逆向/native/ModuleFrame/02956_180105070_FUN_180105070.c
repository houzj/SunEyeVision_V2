
void FUN_180105070(longlong *param_1,longlong param_2,char param_3)

{
  undefined1 *puVar1;
  longlong lVar2;
  
  if ((char)param_1[1] != '\0') {
    *(undefined1 *)(param_1 + 1) = 0;
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar2 = FUN_180106200(param_1 + 0x22,1);
      *(undefined2 *)(lVar2 + -1) = 0x3e;
    }
    else {
      fputc(0x3e,(FILE *)param_1[0xf]);
    }
  }
  FUN_180106160(param_1 + 2,param_2);
  if ((*(int *)((longlong)param_1 + 0x84) < 0) && ((char)param_1[0xe] == '\0')) {
    if (param_3 != '\0') goto LAB_180105123;
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar2 = FUN_180106200(param_1 + 0x22,1);
      *(undefined2 *)(lVar2 + -1) = 10;
    }
    else {
      fputc(10,(FILE *)param_1[0xf]);
    }
  }
  else if (param_3 != '\0') goto LAB_180105123;
  (**(code **)(*param_1 + 0x58))(param_1,(int)param_1[0x10]);
LAB_180105123:
  if ((FILE *)param_1[0xf] == (FILE *)0x0) {
    puVar1 = (undefined1 *)FUN_180106200(param_1 + 0x22,1);
    puVar1[-1] = DAT_18022fb78;
    *puVar1 = 0;
  }
  else {
    fwrite(&DAT_18022fb78,1,1,(FILE *)param_1[0xf]);
  }
  lVar2 = -1;
  do {
    lVar2 = lVar2 + 1;
  } while (*(char *)(param_2 + lVar2) != '\0');
  FUN_180104c60(param_1,param_2);
  *(int *)(param_1 + 0x10) = (int)param_1[0x10] + 1;
  *(undefined1 *)(param_1 + 1) = 1;
  *(undefined1 *)(param_1 + 0xe) = 0;
  return;
}

