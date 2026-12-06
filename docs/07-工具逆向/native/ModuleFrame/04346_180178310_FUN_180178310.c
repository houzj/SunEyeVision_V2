
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180178310(longlong param_1,longlong param_2,longlong *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  ulonglong uVar7;
  undefined1 auStack_168 [32];
  undefined8 *local_148;
  undefined8 *local_140;
  undefined8 local_138;
  undefined8 local_128;
  undefined8 uStack_120;
  longlong local_118;
  ulonglong local_110;
  undefined8 local_108;
  undefined8 uStack_100;
  undefined8 *local_f8;
  ulonglong local_f0;
  longlong *local_e8;
  longlong lStack_e0;
  undefined8 local_d8;
  undefined8 *puStack_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_138 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  *param_4 = uVar3;
  *(undefined4 *)(param_4 + 2) = *(undefined4 *)(param_2 + 0x28);
  param_4[3] = param_3;
  puVar4 = (undefined8 *)FUN_180177f80(*(undefined8 *)(param_1 + 8),param_3[1]);
  uVar1 = puVar4[2];
  uVar7 = uVar1 - *(longlong *)(*param_3 + 0x10);
  if (uVar1 < uVar7) {
    FUN_18003b480(puVar4,uVar7 - uVar1,0);
  }
  else {
    puVar4[2] = uVar7;
    puVar5 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar5 = (undefined8 *)*puVar4;
    }
    *(undefined1 *)((longlong)puVar5 + uVar7) = 0;
  }
  FUN_18001f7a0(puVar4,*param_4,0,0xffffffffffffffff);
  param_4[1] = puVar4;
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),puVar4,param_2);
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[4] = 0;
  }
  else {
    lVar6 = *(longlong *)(param_2 + 0x20);
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(DAT_1802b16b0 + 0x20);
    }
    local_148 = param_4;
    FUN_18016f3c0(param_1,param_4[1],param_4[1],lVar6);
  }
  local_108 = (longlong *)CONCAT44(local_108._4_4_,5);
  local_128._0_4_ = 5;
  local_128._4_4_ = local_108._4_4_;
  local_140 = &local_128;
  local_148 = (undefined8 *)param_2;
  uStack_120 = param_4;
  uStack_100 = param_4;
  cVar2 = FUN_180177400(param_1,param_4[1],param_3[3],*param_4);
  local_128 = (void *)CONCAT44(local_128._4_4_,5);
  uStack_100 = (longlong *)*param_4;
  if (0xf < (ulonglong)uStack_100[3]) {
    uStack_100 = (longlong *)*uStack_100;
  }
  local_d8 = CONCAT44(local_128._4_4_,5);
  uStack_120 = param_4;
  local_108 = param_3;
  local_e8 = param_3;
  lStack_e0 = (longlong)uStack_100;
  puStack_d0 = param_4;
  FUN_180171ba0(*(undefined8 *)(param_1 + 0x60),&local_128,&local_e8,DAT_1802b1584);
  if (((char)uStack_120 != '\0') && (cVar2 == '\0')) {
    local_110 = 0xf;
    local_118 = 0;
    local_128 = (void *)((ulonglong)local_128 & 0xffffffffffffff00);
    lVar6 = param_3[3];
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(param_1 + 0x58);
    }
    if ((&local_128 == *(undefined8 **)(lVar6 + 8)) ||
       (FUN_180006470(&local_128,*(undefined8 **)(lVar6 + 8),0,0xffffffffffffffff), local_118 == 0))
    {
      FUN_180006300(&local_128,"the global scope",0x10);
    }
    else {
      uVar3 = FUN_18016e4c0(&local_e8,&DAT_18020ca24,&local_128);
      puVar4 = (undefined8 *)FUN_18001f730(&local_108,uVar3,&DAT_18020ca24);
      if (&local_128 != puVar4) {
        if (0xf < local_110) {
          operator_delete(local_128);
        }
        local_110 = 0xf;
        local_118 = 0;
        local_128 = (void *)((ulonglong)local_128 & 0xffffffffffffff00);
        FUN_18001f540(&local_128,puVar4);
      }
      if (0xf < local_f0) {
        operator_delete(local_108);
      }
      local_f0 = 0xf;
      local_f8 = (undefined8 *)0x0;
      local_108 = (longlong *)((ulonglong)local_108 & 0xffffffffffffff00);
      if ((undefined8 *)0xf < puStack_d0) {
        operator_delete(local_e8);
      }
    }
    uVar3 = FUN_18016e4c0(local_68,
                          "Note that enum values use C++ scoping rules, meaning that enum values are siblings of their type, not children of it.  Therefore, \""
                          ,*param_4);
    uVar3 = FUN_18001f730(&local_e8,uVar3,"\" must be unique within ");
    uVar3 = FUN_18016e480(&local_88,uVar3,&local_128);
    uVar3 = FUN_18001f730(&local_a8,uVar3,", not just within \"");
    uVar3 = FUN_18016e480(&local_c8,uVar3,*param_3);
    local_148 = (undefined8 *)FUN_18001f730(&local_108,uVar3,&DAT_18020ce60);
    FUN_180176450(param_1,param_4[1],param_2,0);
    if (0xf < local_f0) {
      operator_delete(local_108);
    }
    local_f0 = 0xf;
    local_f8 = (undefined8 *)0x0;
    local_108 = (longlong *)((ulonglong)local_108 & 0xffffffffffffff00);
    if (0xf < local_b0) {
      operator_delete((void *)CONCAT71(uStack_c7,local_c8));
    }
    local_b0 = 0xf;
    local_b8 = 0;
    local_c8 = 0;
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    if ((undefined8 *)0xf < puStack_d0) {
      operator_delete(local_e8);
    }
    puStack_d0 = (undefined8 *)0xf;
    local_d8 = 0;
    local_e8 = (longlong *)((ulonglong)local_e8 & 0xffffffffffffff00);
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
    if (0xf < local_110) {
      operator_delete(local_128);
    }
  }
  local_128 = (void *)param_4[3];
  uStack_120 = (undefined8 *)CONCAT44(uStack_120._4_4_,*(undefined4 *)(param_4 + 2));
  uStack_100 = (longlong *)CONCAT44(uStack_120._4_4_,*(undefined4 *)(param_4 + 2));
  local_108 = local_128;
  local_f8 = param_4;
  FUN_1801717d0(*(longlong *)(param_1 + 0x60) + 0x100,&local_128,&local_108,DAT_1802b1584);
  return;
}

