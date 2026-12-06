
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18009a420(undefined8 param_1,undefined4 param_2,longlong param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  char cVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_1a8 [32];
  undefined4 local_188;
  undefined1 *local_180;
  undefined4 local_178;
  undefined8 local_170;
  undefined4 local_168;
  undefined4 local_164;
  undefined1 *local_160;
  undefined4 local_158;
  undefined1 local_c8;
  undefined7 uStack_c7;
  ulonglong local_b8;
  ulonglong local_b0;
  undefined1 local_a8 [128];
  ulonglong local_28;
  
  local_170 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1a8;
  local_178 = 0;
  if (0 < *(int *)(param_3 + 0x40)) {
    memset(&local_168,0,0x98);
    local_164 = 0x407;
    local_168 = param_2;
    local_160 = local_a8;
    local_158 = FUN_180070ce0(local_a8,&DAT_180226d30,param_3);
    cVar3 = FUN_18001dbc0(0);
    if (cVar3 != '\0') {
      local_b0 = 0xf;
      local_b8 = 0;
      local_c8 = 0;
      FUN_180006300(&local_c8,&DAT_18021cf35,0);
      iVar6 = 0;
      if (0 < *(int *)(param_3 + 0x40)) {
        lVar7 = 0;
        do {
          FUN_18001f7a0(&local_c8,
                        *(undefined8 *)
                         (*(longlong *)(lVar7 + 8 + *(longlong *)(param_3 + 0x48)) + 0x18),0,
                        0xffffffffffffffff);
          FUN_18001f5e0(&local_c8,&DAT_18022549c);
          iVar6 = iVar6 + 1;
          lVar7 = lVar7 + 8;
        } while (iVar6 < *(int *)(param_3 + 0x40));
      }
      uVar1 = local_b8 - 1;
      if (local_b8 < uVar1) {
        std::_Xout_of_range("invalid string position");
        pcVar2 = (code *)swi(3);
        uVar4 = (*pcVar2)();
        return uVar4;
      }
      puVar5 = &local_c8;
      if (0xf < local_b0) {
        puVar5 = (undefined1 *)CONCAT71(uStack_c7,local_c8);
      }
      local_b8 = uVar1;
      puVar5[uVar1] = 0;
      cVar3 = FUN_18001dbc0(0);
      if (cVar3 != '\0') {
        puVar5 = &local_c8;
        if (0xf < local_b0) {
          puVar5 = (undefined1 *)CONCAT71(uStack_c7,local_c8);
        }
        uVar4 = FUN_18001db50();
        local_188 = 0x5f5;
        local_180 = puVar5;
        FUN_180015b40(uVar4,0,"[%s@%d] Report var changed event: %s",
                      "CGlobalVarBindingHandler::ReportGlobalVarValChangedEvent");
      }
      if (0xf < local_b0) {
        operator_delete((void *)CONCAT71(uStack_c7,local_c8));
      }
      local_b0 = 0xf;
      local_b8 = 0;
      local_c8 = 0;
    }
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(7,&local_168,DAT_1802b2180);
    }
    cVar3 = FUN_18001dbc0(1);
    if (cVar3 != '\0') {
      uVar4 = FUN_18001db50();
      local_188 = 0x5f9;
      local_180 = local_a8;
      FUN_180015b40(uVar4,1,"[%s@%d] Report global var changed, %s",
                    "CGlobalVarBindingHandler::ReportGlobalVarValChangedEvent");
    }
  }
  return 0;
}

