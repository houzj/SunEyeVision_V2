
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180122e50(int *param_1,char *param_2,undefined4 param_3,longlong param_4,longlong *param_5,
             undefined8 param_6,char *param_7)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_d8 [32];
  longlong local_b8;
  longlong *local_b0;
  char *local_a8;
  longlong *local_a0;
  char *local_98;
  longlong local_88 [2];
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_88[1] = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if ((param_2 == (char *)0x0) || (param_4 == 0)) {
    uVar4 = 0xe0000001;
  }
  else {
    iVar1 = *param_1;
    uVar5 = *(undefined8 *)(param_1 + 2);
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_b8 = CONCAT44(local_b8._4_4_,0x634);
        FUN_180015b40(uVar5,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::SetImage");
      }
      uVar4 = 0xe0000302;
    }
    else {
      uVar6 = FUN_18008e6f0();
      cVar2 = FUN_180108eb0(uVar6,iVar1);
      lVar7 = 0;
      lVar8 = param_4;
      if (cVar2 != '\0') {
        local_88[0] = 0;
        uVar6 = FUN_18008f160();
        local_a0 = local_88;
        local_a8 = param_7;
        local_b0 = param_5;
        local_b8 = param_4;
        iVar3 = FUN_1800ef1c0(uVar6,iVar1,param_2,param_3);
        lVar8 = local_88[0];
        if ((iVar3 != 0) && (cVar2 = FUN_18001dbc0(4), lVar8 = param_4, cVar2 != '\0')) {
          uVar6 = FUN_18001db50();
          local_a0 = param_5;
          local_b0 = (longlong *)CONCAT44(local_b0._4_4_,iVar1);
          local_b8 = CONCAT44(local_b8._4_4_,0x642);
          local_a8 = param_2;
          FUN_180015b40(uVar6,4,
                        "[%s@%d] GetSafePointerResultCache SetImage fail, module[%d], param name[%s], data len[%d]"
                        ,"CUserModuleDelegate::SetImage");
        }
      }
      local_60 = 0xf;
      local_68 = 0;
      local_78 = 0;
      if (*param_2 != '\0') {
        lVar7 = -1;
        do {
          lVar7 = lVar7 + 1;
        } while (param_2[lVar7] != '\0');
      }
      FUN_180006300(&local_78,param_2,lVar7);
      uVar5 = FUN_18008e7e0(uVar5);
      local_98 = param_7;
      local_b0 = param_5;
      local_b8 = lVar8;
      uVar4 = FUN_1800c9d80(uVar5,iVar1,&local_78,param_3);
      if (0xf < local_60) {
        operator_delete((void *)CONCAT71(uStack_77,local_78));
      }
    }
  }
  return uVar4;
}

