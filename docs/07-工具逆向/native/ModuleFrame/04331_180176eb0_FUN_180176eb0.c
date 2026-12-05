
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180176eb0(longlong param_1,undefined8 *param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  int iVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined1 auStack_118 [32];
  undefined8 local_f8;
  undefined8 local_e8;
  undefined8 uStack_e0;
  longlong local_d8;
  longlong local_d0;
  undefined8 local_c8;
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_c0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,8);
  uStack_e0 = param_4;
  local_d8 = param_1;
  local_d0 = param_4;
  local_c8 = param_3;
  cVar2 = FUN_180177870(*(undefined8 *)(param_1 + 8),param_2,&local_e8);
  if (cVar2 == '\0') {
    lVar1 = *(longlong *)(param_1 + 8);
    local_e8 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      local_e8 = (undefined8 *)*param_2;
    }
    FUN_180191ed0(lVar1 + 0x138,&local_d0,&local_e8);
    iVar5 = _DAT_1802b1588;
    uVar6 = uRam00000001802b158c;
    uVar7 = uRam00000001802b1590;
    uVar8 = uRam00000001802b1594;
    if ((local_d0 != *(longlong *)(lVar1 + 0x138)) && ((int *)(local_d0 + 0x18) != (int *)0x0)) {
      iVar5 = *(int *)(local_d0 + 0x18);
      uVar6 = *(undefined4 *)(local_d0 + 0x1c);
      uVar7 = *(undefined4 *)(local_d0 + 0x20);
      uVar8 = *(undefined4 *)(local_d0 + 0x24);
    }
    local_e8 = (undefined8 *)CONCAT44(uVar6,iVar5);
    uStack_e0 = CONCAT44(uVar8,uVar7);
    if (iVar5 == 8) {
      return;
    }
    uVar3 = FUN_18016e4c0(local_58,&DAT_18020ca24,param_2);
    uVar3 = FUN_18001f730(&local_98,uVar3,
                          "\" is already defined (as something other than a package) in file \"");
    puVar4 = (undefined8 *)0x0;
    switch(iVar5) {
    default:
      break;
    case 1:
    case 4:
    case 6:
      puVar4 = *(undefined8 **)(uStack_e0 + 0x10);
      break;
    case 2:
      puVar4 = *(undefined8 **)(uStack_e0 + 0x30);
      break;
    case 3:
    case 7:
      puVar4 = *(undefined8 **)(*(longlong *)(uStack_e0 + 0x10) + 0x10);
      break;
    case 5:
      puVar4 = *(undefined8 **)(*(longlong *)(uStack_e0 + 0x18) + 0x10);
    }
    uVar3 = FUN_18016e480(&local_78,uVar3,*puVar4);
    local_f8 = FUN_18001f730(&local_b8,uVar3,&DAT_18020ce60);
    FUN_180176450(local_d8,param_2,local_c8,0);
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
    local_60 = 0xf;
    local_68 = 0;
    local_78 = 0;
    if (0xf < local_80) {
      operator_delete((void *)CONCAT71(uStack_97,local_98));
    }
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    if (local_40 < 0x10) {
      return;
    }
  }
  else {
    local_e8 = (undefined8 *)FUN_18015d1c0(param_2,0x2e,0xffffffffffffffff);
    if (local_e8 == (undefined8 *)0xffffffffffffffff) {
      FUN_18018c2d0(param_1,param_2,param_2,param_3);
      return;
    }
    uVar3 = FUN_18008d0b0(param_2,&local_b8,0,local_e8);
    local_d8 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar3);
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    FUN_180176eb0(param_1,local_d8,local_c8,local_d0);
    uVar3 = FUN_18008d0b0(param_2,&local_98,(longlong)local_e8 + 1,0xffffffffffffffff);
    FUN_18018c2d0(param_1,uVar3,param_2,local_c8);
    if (local_80 < 0x10) {
      return;
    }
    local_58[0] = (void *)CONCAT71(uStack_97,local_98);
  }
  operator_delete(local_58[0]);
  return;
}

