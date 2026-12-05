
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800a6440(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  char *local_80;
  undefined4 local_78;
  undefined8 *local_70;
  undefined4 local_68 [2];
  undefined8 local_60;
  undefined4 local_58;
  undefined1 local_54;
  undefined2 local_53;
  undefined1 local_51;
  undefined8 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_60 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_58 = *(undefined4 *)(param_1 + 0x2c);
  local_54 = 0;
  local_53 = 0;
  local_51 = 0;
  local_50 = *(undefined8 *)(param_1 + 0xf8);
  local_68[0] = 0;
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  local_80 = (char *)local_68;
  local_88 = param_2;
  iVar2 = FUN_180120aa0(&DAT_1802b3b2c,&local_58,"CmpSrcFloat",0);
  if (iVar2 == 0) {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_80 = (char *)local_68;
    local_88 = param_3;
    iVar2 = FUN_180120aa0(&DAT_1802b3b2c,&local_58,"CmpDstFloat",0);
    if (iVar2 == 0) {
      return 0;
    }
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar2;
    }
    local_70 = (undefined8 *)FUN_18008f870(local_48,iVar2);
    if (0xf < (ulonglong)local_70[3]) {
      local_70 = (undefined8 *)*local_70;
    }
    uVar3 = FUN_18001db50();
    local_78 = *(undefined4 *)(param_1 + 0x2c);
    local_80 = "CmpSrcDouble";
    local_88 = CONCAT44(local_88._4_4_,0x47a);
    FUN_180015b40(uVar3,4,
                  "[%s@%d] Get break dst compare value <%s> failed, loopId=%d, error code=%s",
                  "CGroupNode::GetBreakCmpDoubleValue");
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar2;
    }
    local_70 = (undefined8 *)FUN_18008f870(local_48,iVar2);
    if (0xf < (ulonglong)local_70[3]) {
      local_70 = (undefined8 *)*local_70;
    }
    uVar3 = FUN_18001db50();
    local_78 = *(undefined4 *)(param_1 + 0x2c);
    local_80 = "CmpSrcDouble";
    local_88 = CONCAT44(local_88._4_4_,0x473);
    FUN_180015b40(uVar3,4,
                  "[%s@%d] Get break src compare value <%s> failed, loopId=%d, error code=%s",
                  "CGroupNode::GetBreakCmpDoubleValue");
  }
  if (0xf < local_30) {
    operator_delete(local_48[0]);
  }
  return iVar2;
}

