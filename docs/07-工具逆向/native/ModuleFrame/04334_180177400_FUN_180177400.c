
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8
FUN_180177400(longlong param_1,undefined8 *param_2,void *param_3,undefined8 *param_4,
             undefined8 param_5,longlong *param_6)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined1 auStack_158 [32];
  undefined8 local_138;
  undefined1 local_128 [8];
  undefined8 *local_120;
  undefined8 local_118;
  undefined8 local_108;
  undefined8 uStack_100;
  undefined8 local_f8;
  ulonglong local_f0;
  void *local_e8;
  undefined8 *puStack_e0;
  longlong local_d8;
  ulonglong uStack_d0;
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
  ulonglong local_30;
  
  local_118 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  if (param_3 == (void *)0x0) {
    param_3 = *(void **)(param_1 + 0x58);
  }
  local_108 = (void *)*param_6;
  uStack_100 = (undefined8 *)param_6[1];
  cVar1 = FUN_180177870(*(undefined8 *)(param_1 + 8),param_2,&local_108);
  if (cVar1 == '\0') {
    lVar4 = *(longlong *)(param_1 + 8);
    local_120 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      local_120 = (undefined8 *)*param_2;
    }
    FUN_180191ed0(lVar4 + 0x138,&local_108,&local_120);
    uVar6 = _DAT_1802b1588;
    uVar7 = uRam00000001802b158c;
    uVar8 = uRam00000001802b1590;
    uVar9 = uRam00000001802b1594;
    if ((local_108 != (void *)*(longlong *)(lVar4 + 0x138)) &&
       ((undefined4 *)((longlong)local_108 + 0x18) != (undefined4 *)0x0)) {
      uVar6 = *(undefined4 *)((longlong)local_108 + 0x18);
      uVar7 = *(undefined4 *)((longlong)local_108 + 0x1c);
      uVar8 = *(undefined4 *)((longlong)local_108 + 0x20);
      uVar9 = *(undefined4 *)((longlong)local_108 + 0x24);
    }
    local_108 = (void *)CONCAT44(uVar7,uVar6);
    uStack_100 = (undefined8 *)CONCAT44(uVar9,uVar8);
    puVar3 = (undefined8 *)FUN_180184580(&local_108);
    if (puVar3 == *(undefined8 **)(param_1 + 0x58)) {
      lVar4 = FUN_18015d1c0(param_2,0x2e,0xffffffffffffffff);
      if (lVar4 == -1) {
        uVar2 = FUN_18016e4c0(&local_e8,&DAT_18020ca24,param_2);
        local_138 = FUN_18001f730(&local_108,uVar2,"\" is already defined.");
        FUN_180176450(param_1,param_2,param_5,0);
        if (0xf < local_f0) {
          operator_delete(local_108);
        }
        local_f0 = 0xf;
        local_f8 = 0;
        local_108 = (void *)((ulonglong)local_108 & 0xffffffffffffff00);
        local_68[0] = local_e8;
        local_50 = uStack_d0;
      }
      else {
        uVar2 = FUN_18008d0b0(param_2,local_68,0,lVar4);
        uVar5 = FUN_18008d0b0(param_2,&local_e8,lVar4 + 1,0xffffffffffffffff);
        uVar5 = FUN_180150750(&local_a8,&DAT_18020ca24,uVar5);
        uVar5 = FUN_18001f730(&local_c8,uVar5,"\" is already defined in \"");
        uVar2 = FUN_18001f4b0(&local_88,uVar5,uVar2);
        local_138 = FUN_18001f730(&local_108,uVar2,&DAT_18020ce60);
        FUN_180176450(param_1,param_2,param_5,0);
        if (0xf < local_f0) {
          operator_delete(local_108);
        }
        local_f0 = 0xf;
        local_f8 = 0;
        local_108 = (void *)((ulonglong)local_108 & 0xffffffffffffff00);
        if (0xf < local_70) {
          operator_delete((void *)CONCAT71(uStack_87,local_88));
        }
        local_70 = 0xf;
        local_78 = 0;
        local_88 = 0;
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
        if (0xf < uStack_d0) {
          operator_delete(local_e8);
        }
        uStack_d0 = 0xf;
        local_d8 = 0;
        local_e8 = (void *)((ulonglong)local_e8 & 0xffffffffffffff00);
      }
    }
    else {
      uVar2 = FUN_18016e4c0(local_68,&DAT_18020ca24,param_2);
      uVar2 = FUN_18001f730(&local_c8,uVar2,"\" is already defined in file \"");
      uVar2 = FUN_18016e480(&local_a8,uVar2,*puVar3);
      local_138 = FUN_18001f730(&local_e8,uVar2,&DAT_18020ce60);
      FUN_180176450(param_1,param_2,param_5,0);
      if (0xf < uStack_d0) {
        operator_delete(local_e8);
      }
      uStack_d0 = 0xf;
      local_d8 = 0;
      local_e8 = (void *)((ulonglong)local_e8 & 0xffffffffffffff00);
      if (0xf < local_90) {
        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
      }
      local_90 = 0xf;
      local_98 = 0;
      local_a8 = 0;
      if (0xf < local_b0) {
        operator_delete((void *)CONCAT71(uStack_c7,local_c8));
      }
      local_b0 = 0xf;
      local_b8 = 0;
      local_c8 = 0;
    }
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  else {
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    local_d8 = *param_6;
    uStack_d0 = param_6[1];
    local_108 = param_3;
    uStack_100 = param_4;
    local_e8 = param_3;
    puStack_e0 = param_4;
    FUN_180171ba0(*(undefined8 *)(param_1 + 0x60),&local_108,&local_e8,DAT_1802b1584);
    if ((char)uStack_100 != '\0') {
      return 1;
    }
    local_128[0] = 0;
    uVar2 = FUN_180193b80(local_68,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0xe0f);
    uVar2 = FUN_180193d70(uVar2,&DAT_18020ca24);
    uVar2 = FUN_180193cb0(uVar2,param_2);
    uVar2 = FUN_180193d70(uVar2,
                          "\" not previously defined in symbols_by_name_, but was defined in symbols_by_parent_; this shouldn\'t be possible."
                         );
    FUN_180193ca0(local_128,uVar2);
    FUN_180193c40(local_68);
  }
  return 0;
}

