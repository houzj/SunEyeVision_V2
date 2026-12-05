
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800a5570(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined4 *local_70;
  undefined8 *local_68;
  undefined4 local_58 [2];
  undefined8 local_50;
  undefined4 local_48;
  undefined1 local_44;
  undefined2 local_43;
  undefined1 local_41;
  undefined8 local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_50 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_48 = *(undefined4 *)(param_1 + 0x2c);
  local_44 = 0;
  local_43 = 0;
  local_41 = 0;
  local_40 = *(undefined8 *)(param_1 + 0xf8);
  local_58[0] = 0;
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  local_78 = param_1 + 0x21c;
  local_70 = local_58;
  iVar2 = FUN_18011e990(&DAT_1802b3b2c,&local_48,"StartIndex",0);
  if (iVar2 == 0) {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_78 = param_1 + 0x220;
    local_70 = local_58;
    iVar2 = FUN_18011e990(&DAT_1802b3b2c,&local_48,"EndIndex",0);
    if (iVar2 == 0) {
      return 0;
    }
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar2;
    }
    local_68 = (undefined8 *)FUN_18008f870(local_38,iVar2);
    if (0xf < (ulonglong)local_68[3]) {
      local_68 = (undefined8 *)*local_68;
    }
    uVar3 = FUN_18001db50();
    local_70 = (undefined4 *)CONCAT44(local_70._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_78 = CONCAT44(local_78._4_4_,0x3c3);
    FUN_180015b40(uVar3,4,"[%s@%d] Get loop stop index failed, loopId=%d, errCode=%s",
                  "CGroupNode::GetLoopRangeFromSubRecord");
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar2;
    }
    local_68 = (undefined8 *)FUN_18008f870(local_38,iVar2);
    if (0xf < (ulonglong)local_68[3]) {
      local_68 = (undefined8 *)*local_68;
    }
    uVar3 = FUN_18001db50();
    local_70 = (undefined4 *)CONCAT44(local_70._4_4_,*(undefined4 *)(param_1 + 0x2c));
    local_78 = CONCAT44(local_78._4_4_,0x3bc);
    FUN_180015b40(uVar3,4,"[%s@%d] Get loop start index failed, loopId=%d, errCode=%s",
                  "CGroupNode::GetLoopRangeFromSubRecord");
  }
  if (0xf < local_20) {
    operator_delete(local_38[0]);
  }
  return iVar2;
}

