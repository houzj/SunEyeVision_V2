
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetImageEx(longlong param_1,longlong param_2,undefined4 param_3,longlong param_4,
               longlong param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined8 *local_80;
  longlong local_78;
  undefined8 *local_70;
  undefined8 local_68;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
                    /* 0x130910  103  VM_M_GetImageEx */
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) || (param_5 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    local_58 = 0;
    uVar3 = FUN_18008e7b0();
    local_68 = 0x40;
    local_70 = (undefined8 *)(param_4 + 0xd);
    local_80 = &local_58;
    local_78 = param_5;
    local_88 = param_4;
    uVar2 = FUN_180121b30(uVar3,param_1,param_2,param_3);
    *(undefined4 *)(param_4 + 8) = (undefined4)local_58;
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_50,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,param_3);
      local_88 = CONCAT44(local_88._4_4_,0xc6);
      local_80 = (undefined8 *)param_2;
      local_70 = puVar4;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetImage(szName=%s, nIndex=%d) return code: %s",
                    "VM_M_GetImageEx");
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  return uVar2;
}

