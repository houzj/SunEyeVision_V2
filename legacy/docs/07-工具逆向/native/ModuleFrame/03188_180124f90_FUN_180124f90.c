
undefined8 FUN_180124f90(undefined8 param_1,int *param_2,int *param_3)

{
  char cVar1;
  undefined8 uVar2;
  
  if ((param_2 == (int *)0x0) || (param_3 == (int *)0x0)) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18001db50();
      FUN_180015b40(uVar2,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetModuleId",0x828);
    }
    uVar2 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    if (*param_2 == -1) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18001db50();
        FUN_180015b40(uVar2,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetModuleId",0x82f);
      }
      uVar2 = 0xe0000006;
    }
    else {
      *param_3 = *param_2;
      uVar2 = 0;
    }
  }
  return uVar2;
}

