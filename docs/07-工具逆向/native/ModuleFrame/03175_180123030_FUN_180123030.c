
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180123030(undefined8 param_1,int *param_2,longlong *param_3,undefined4 param_4,longlong param_5,
             int param_6)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_b8 [32];
  longlong local_98;
  int local_90;
  longlong *local_88;
  int local_80;
  longlong local_78 [2];
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_78[1] = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == 0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0x650);
      FUN_180015b40(uVar5,4,"[%s@%d] Param value is null","CUserModuleDelegate::SetPointset");
    }
    uVar4 = 0xe0000001;
  }
  else {
    iVar1 = *param_2;
    uVar5 = *(undefined8 *)(param_2 + 2);
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_98 = CONCAT44(local_98._4_4_,0x658);
        FUN_180015b40(uVar5,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::SetPointset");
      }
      uVar4 = 0xe0000302;
    }
    else {
      uVar6 = FUN_18008e6f0();
      cVar2 = FUN_180108eb0(uVar6,iVar1);
      lVar7 = 0;
      lVar8 = param_5;
      if (cVar2 != '\0') {
        local_78[0] = 0;
        uVar6 = FUN_18008f160();
        local_88 = local_78;
        local_90 = param_6;
        local_98 = param_5;
        iVar3 = FUN_1800eea40(uVar6,iVar1,param_3,param_4);
        lVar8 = local_78[0];
        if ((iVar3 != 0) && (cVar2 = FUN_18001dbc0(4), lVar8 = param_5, cVar2 != '\0')) {
          uVar6 = FUN_18001db50();
          local_80 = param_6;
          local_98 = CONCAT44(local_98._4_4_,0x666);
          local_90 = iVar1;
          local_88 = param_3;
          FUN_180015b40(uVar6,4,
                        "[%s@%d] GetSafePointerResultCache SetPointset fail, module[%d], param name[%s], data len[%d]"
                        ,"CUserModuleDelegate::SetPointset");
        }
      }
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      if ((char)*param_3 != '\0') {
        lVar7 = -1;
        do {
          lVar7 = lVar7 + 1;
        } while (*(char *)((longlong)param_3 + lVar7) != '\0');
      }
      FUN_180006300(&local_68,param_3,lVar7);
      uVar6 = FUN_18008e7e0(uVar5);
      local_90 = param_6;
      local_98 = lVar8;
      local_88 = (longlong *)uVar5;
      uVar4 = FUN_1800c9e40(uVar6,iVar1,&local_68,param_4);
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
    }
  }
  return uVar4;
}

