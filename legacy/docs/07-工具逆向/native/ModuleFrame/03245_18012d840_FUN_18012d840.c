
undefined8 FUN_18012d840(undefined8 param_1,int *param_2,longlong param_3)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  
  if ((param_2 == (int *)0x0) || (param_3 == 0)) {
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
        FUN_180015b40(uVar3,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::RequestChangeSol",0xf53);
      }
      uVar3 = 0xe0000302;
    }
    else {
      cVar2 = FUN_18001dbc0(2);
      if (cVar2 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,2,"[%s@%d] Module[%d] request change sol, path=%s",
                      "CUserModuleDelegate::RequestChangeSol",0xf57,iVar1,param_3);
      }
      if (PTR_FUN_1802a6258 == (undefined *)0x0) {
        uVar3 = 0xe000000f;
      }
      else {
        uVar3 = (*(code *)PTR_FUN_1802a6258)(0xf,param_3,DAT_1802b2180);
      }
    }
  }
  return uVar3;
}

