
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetImage(longlong param_1,longlong param_2,int param_3,undefined8 *param_4)

{
  uint uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  char cVar5;
  undefined1 auStack_b8 [32];
  ulonglong local_98;
  longlong local_90;
  ulonglong local_88;
  undefined4 local_80;
  int local_78;
  undefined8 *local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x131570  201  VM_M_SetImage */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == (undefined8 *)0x0)) || (param_3 != 0)) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar5 = '\x01';
    if ((*(char *)((longlong)param_4 + 0xc) != '\x01') || (DAT_1802b229c != '\0')) {
      cVar5 = '\0';
    }
    uVar1 = *(uint *)(param_4 + 1);
    uVar4 = *param_4;
    FUN_18008e7b0();
    local_88 = 0;
    local_90 = CONCAT71(local_90._1_7_,cVar5);
    local_98 = (ulonglong)uVar1;
    uVar3 = FUN_180122e50(param_1,param_2,0,uVar4);
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      local_70 = (undefined8 *)FUN_18008f870(local_68,uVar3);
      if (0xf < (ulonglong)local_70[3]) {
        local_70 = (undefined8 *)*local_70;
      }
      uVar4 = FUN_18001db50();
      local_80 = *(undefined4 *)(param_4 + 1);
      local_88 = local_88 & 0xffffffff00000000;
      local_98 = CONCAT44(local_98._4_4_,0x17c);
      local_90 = param_2;
      local_78 = (int)cVar5;
      FUN_180015b40(uVar4,0,
                    "[%s@%d] VM_M_SetImage(szName=%s, nIndex=%d, imgSize=%u, copyMode=%d) return code: %s"
                    ,"VM_M_SetImage");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  return uVar3;
}

