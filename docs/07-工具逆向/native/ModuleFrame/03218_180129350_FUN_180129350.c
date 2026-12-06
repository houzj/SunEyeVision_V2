
undefined8 FUN_180129350(undefined8 param_1,int *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  
  if (param_2 == (int *)0x0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::SetNotifyEventCallBack",0xc06);
    }
    uVar3 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar1 = *param_2;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::SetNotifyEventCallBack",0xc0d);
      }
      uVar3 = 0xe0000006;
    }
    else {
      cVar2 = FUN_18001dbc0(2);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,2,"[%s@%d] Module %d set notify event callback",
                      "CUserModuleDelegate::SetNotifyEventCallBack",0xc11,iVar1);
      }
      FUN_18003bc30(iVar1,param_3,param_4);
      uVar3 = 0;
    }
  }
  return uVar3;
}

