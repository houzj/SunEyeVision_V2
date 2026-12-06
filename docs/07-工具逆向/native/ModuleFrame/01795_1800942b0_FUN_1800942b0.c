
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

undefined4
FUN_1800942b0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined4 param_4,
             longlong *param_5,undefined1 param_6)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  undefined8 *local_170;
  undefined8 *local_168;
  undefined8 *local_160;
  undefined8 *local_158;
  undefined8 local_148;
  void *local_140 [3];
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_148 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  if (*param_5 == 0) {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18001db50();
      local_178 = 0x69;
      local_170 = param_3;
      FUN_180015b40(uVar3,0,"[%s@%d] Can not find any subscribe record, output name=%s",
                    "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    }
    return 0xe000031b;
  }
  switch(param_4) {
  case 1:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180094820(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_c0,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x74;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (int, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_c0[0];
    local_e8 = local_a8;
    goto joined_r0x000180094473;
  case 2:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180094da0(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_100,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x78;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (float, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
joined_r0x000180094473:
    if (local_e8 < 0x10) {
      return uVar2;
    }
    goto LAB_1800947db;
  case 3:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_1800958f0(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_140,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x80;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (string, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_140[0];
    local_48 = local_128;
    break;
  case 4:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180096060(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_120,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x84;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (int, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_120[0];
    local_48 = local_108;
    break;
  case 5:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180096600(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_e0,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x88;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (float, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_e0[0];
    local_48 = local_c8;
    break;
  case 6:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180096b80(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_a0,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x8c;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (string, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_a0[0];
    local_48 = local_88;
    break;
  case 7:
    local_178 = CONCAT31(local_178._1_3_,param_6);
    uVar2 = FUN_180095350(param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 == '\0') {
      return uVar2;
    }
    local_160 = (undefined8 *)FUN_18008f870(local_80,uVar2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x7c;
    local_168 = param_3;
    FUN_180015b40(uVar3,0,"[%s@%d] ##[Global %d]## prepare var binding (double, %s), return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_80[0];
    local_48 = local_68;
    break;
  default:
    uVar2 = 0xe0000001;
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return 0xe0000001;
    }
    local_158 = (undefined8 *)FUN_18008f870(local_60,0xe0000001);
    if (0xf < (ulonglong)local_158[3]) {
      local_158 = (undefined8 *)*local_158;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar3 = FUN_18001db50();
    local_168 = (undefined8 *)CONCAT44(local_168._4_4_,param_4);
    local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_2);
    local_178 = 0x90;
    local_160 = param_3;
    FUN_180015b40(uVar3,4,"[%s@%d] ##[Global %d]## unknown type[%d] for field name[%s], return %s",
                  "CGlobalVarBindingHandler::ProcessOneGlobalVar");
    local_100[0] = local_60[0];
  }
  if (0xf < local_48) {
LAB_1800947db:
    operator_delete(local_100[0]);
  }
  return uVar2;
}

