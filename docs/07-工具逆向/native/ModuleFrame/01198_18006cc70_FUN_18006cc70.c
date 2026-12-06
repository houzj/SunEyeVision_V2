
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18006cc70(undefined8 param_1,undefined4 param_2,int param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined4 local_80;
  int local_78;
  int local_70;
  undefined8 local_68;
  char local_58 [64];
  ulonglong local_18;
  
  local_68 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_88 = 0x1f34;
    local_80 = param_2;
    local_78 = param_3;
    FUN_180015b40(uVar3,2,"[%s@%d] Set Module[%d] ImageBufferNodeNum [%d]",
                  "CControlDelegate::SetImageBufferNodeNum");
  }
  _itoa(param_3,local_58,10);
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  plVar4 = (longlong *)FUN_1800b6d40(&DAT_1802b3ad0,param_2);
  if (plVar4 == (longlong *)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_88 = 0x1f3c;
      local_80 = param_2;
      FUN_180015b40(uVar3,4,"[%s@%d] Can\'t find Module[%d]",
                    "CControlDelegate::SetImageBufferNodeNum");
    }
    uVar3 = 0xe0000007;
  }
  else {
    iVar2 = (**(code **)(*plVar4 + 0x18))(plVar4,"BuffNodeNum",local_58,0x40);
    if (iVar2 != 0) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_88 = 0x1f44;
        local_80 = param_2;
        local_78 = param_3;
        local_70 = iVar2;
        FUN_180015b40(uVar3,4,"[%s@%d] Set module[%d] ImageBufferNodeNum[%d] fail %x",
                      "CControlDelegate::SetImageBufferNodeNum");
      }
    }
    uVar3 = 0;
  }
  return uVar3;
}

