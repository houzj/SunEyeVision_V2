
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180040490(undefined8 param_1,int param_2)

{
  char cVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_88 [32];
  undefined1 local_68 [16];
  undefined8 local_58;
  undefined8 local_50;
  undefined1 *local_48;
  undefined8 local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  cVar1 = FUN_1800441e0(param_1,3000);
  if (cVar1 == '\0') {
    uVar3 = 0xe000001e;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar3 = FUN_180108fc0(&DAT_1802b2890,param_2);
    if (((int)uVar3 == 0) && (uVar3 = uVar3 & 0xffffffff, param_2 == 100000)) {
      local_20 = 0xf;
      local_28 = 0;
      local_38 = 0;
      FUN_180006300(&local_38,"#ProcedureThatGroupBelongTo#",0x1c);
      local_48 = local_68;
      local_50 = 0xf;
      local_58 = 0;
      local_68[0] = 0;
      FUN_180006470(local_68,&local_38,0,0xffffffffffffffff);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      uVar2 = FUN_180108b00(&DAT_1802b2890,100000,local_68);
      uVar3 = (ulonglong)uVar2;
      if (0xf < local_20) {
        operator_delete((void *)CONCAT71(uStack_37,local_38));
      }
    }
  }
  return uVar3;
}

