
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_SetImageEx(longlong param_1,longlong param_2,undefined4 param_3,undefined8 *param_4,
               longlong param_5)

{
  uint uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  char cVar5;
  undefined1 auStack_c8 [32];
  ulonglong local_a8;
  longlong local_a0;
  longlong local_98;
  undefined4 local_90;
  int local_88;
  undefined8 *local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
                    /* 0x1316d0  203  VM_M_SetImageEx */
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == (undefined8 *)0x0)) || (param_5 == 0)) {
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
    local_98 = param_5;
    local_a0 = CONCAT71(local_a0._1_7_,cVar5);
    local_a8 = (ulonglong)uVar1;
    uVar3 = FUN_180122e50(param_1,param_2,param_3,uVar4);
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      local_80 = (undefined8 *)FUN_18008f870(local_78,uVar3);
      if (0xf < (ulonglong)local_80[3]) {
        local_80 = (undefined8 *)*local_80;
      }
      uVar4 = FUN_18001db50();
      local_90 = *(undefined4 *)(param_4 + 1);
      local_98 = CONCAT44(local_98._4_4_,param_3);
      local_a8 = CONCAT44(local_a8._4_4_,0x191);
      local_a0 = param_2;
      local_88 = (int)cVar5;
      FUN_180015b40(uVar4,0,
                    "[%s@%d] VM_M_SetImage(szName=%s, nIndex=%d, imgSize=%u, copyMode=%d) return code: %s"
                    ,"VM_M_SetImageEx");
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
    }
  }
  return uVar3;
}

