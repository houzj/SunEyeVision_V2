
undefined8 FUN_180125070(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  if (param_3 == (longlong *)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18001db50();
      FUN_180015b40(uVar2,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetModuleHandleById"
                    ,0x83b);
    }
    uVar2 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    lVar3 = FUN_1800b6e80(&DAT_1802b3ad0,param_2);
    if (lVar3 == 0) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18001db50();
        FUN_180015b40(uVar2,4,"[%s@%d] Module handle not found for input module id=%d",
                      "CUserModuleDelegate::GetModuleHandleById",0x842,param_2);
      }
      uVar2 = 0xe0000302;
    }
    else {
      *param_3 = lVar3;
      uVar2 = 0;
    }
  }
  return uVar2;
}

