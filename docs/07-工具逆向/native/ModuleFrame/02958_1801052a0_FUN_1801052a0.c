
void FUN_1801052a0(longlong *param_1,char param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  longlong lVar3;
  
  *(int *)(param_1 + 0x10) = (int)param_1[0x10] + -1;
  *(int *)((longlong)param_1 + 0x6c) = *(int *)((longlong)param_1 + 0x6c) + -1;
  lVar2 = *(longlong *)(param_1[2] + (longlong)*(int *)((longlong)param_1 + 0x6c) * 8);
  if ((char)param_1[1] == '\0') {
    if ((*(int *)((longlong)param_1 + 0x84) < 0) && (param_2 == '\0')) {
      if ((FILE *)param_1[0xf] == (FILE *)0x0) {
        lVar3 = FUN_180106200(param_1 + 0x22,1);
        *(undefined2 *)(lVar3 + -1) = 10;
      }
      else {
        fputc(10,(FILE *)param_1[0xf]);
      }
      (**(code **)(*param_1 + 0x58))(param_1,(int)param_1[0x10]);
    }
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar3 = FUN_180106200(param_1 + 0x22,2);
      *(undefined2 *)(lVar3 + -1) = DAT_18022fe58;
      *(undefined1 *)(lVar3 + 1) = 0;
    }
    else {
      fwrite(&DAT_18022fe58,1,2,(FILE *)param_1[0xf]);
    }
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (*(char *)(lVar2 + lVar3) != '\0');
    FUN_180104c60(param_1,lVar2);
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      puVar1 = (undefined1 *)FUN_180106200(param_1 + 0x22,1);
      puVar1[-1] = DAT_18022fbac;
      *puVar1 = 0;
    }
    else {
      fwrite(&DAT_18022fbac,1,1,(FILE *)param_1[0xf]);
    }
  }
  else if ((FILE *)param_1[0xf] == (FILE *)0x0) {
    lVar2 = FUN_180106200(param_1 + 0x22,2);
    *(undefined2 *)(lVar2 + -1) = DAT_18022fe50;
    *(undefined1 *)(lVar2 + 1) = 0;
  }
  else {
    fwrite(&DAT_18022fe50,1,2,(FILE *)param_1[0xf]);
  }
  if (*(int *)((longlong)param_1 + 0x84) == (int)param_1[0x10]) {
    *(undefined4 *)((longlong)param_1 + 0x84) = 0xffffffff;
  }
  if (((int)param_1[0x10] == 0) && (param_2 == '\0')) {
    if ((FILE *)param_1[0xf] == (FILE *)0x0) {
      lVar2 = FUN_180106200(param_1 + 0x22,1);
      *(undefined2 *)(lVar2 + -1) = 10;
    }
    else {
      fputc(10,(FILE *)param_1[0xf]);
    }
  }
  *(undefined1 *)(param_1 + 1) = 0;
  return;
}

