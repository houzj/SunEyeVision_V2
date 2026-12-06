
undefined8 FUN_180080b50(longlong param_1,longlong param_2,char param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  int iVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *local_res8;
  longlong local_res10 [2];
  longlong local_res20;
  undefined8 uVar11;
  longlong lVar12;
  undefined1 local_48 [16];
  
  uVar11 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x18;
  local_res10[0] = param_2;
  local_res20 = lVar1;
  iVar6 = _Mtx_lock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  lVar2 = param_1 + 0x10;
  lVar12 = lVar2;
  iVar6 = _Mtx_lock(lVar2);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  if (*(longlong *)(param_1 + 0xb8) != 0) {
    lVar7 = FUN_180081c40(param_1 + 0xb0,local_res10);
    lVar3 = *(longlong *)(param_1 + 0xc0);
    puVar9 = *(undefined8 **)(lVar3 + lVar7 * 0x10);
    puVar4 = *(undefined8 **)(param_1 + 0xb0);
    while( true ) {
      puVar8 = puVar4;
      if (*(undefined8 **)(lVar3 + lVar7 * 0x10) != puVar4) {
        puVar8 = (undefined8 *)**(undefined8 **)(lVar3 + lVar7 * 0x10 + 8);
      }
      puVar10 = puVar4;
      puVar5 = local_res8;
      if ((puVar9 == puVar8) || (puVar10 = puVar9, puVar5 = puVar9, param_2 == puVar9[2])) break;
      puVar9 = (undefined8 *)*puVar9;
    }
    local_res8 = puVar5;
    if (puVar10 != *(undefined8 **)(param_1 + 0xb0)) {
      FUN_180081320(param_1,param_2);
      FUN_180081740(param_1 + 0xb0,&local_res8,puVar10);
      uVar11 = 1;
      goto LAB_180080c88;
    }
  }
  if (param_3 != '\0') {
    FUN_1800822b0(param_1 + 0x70,local_48,local_res10,DAT_1802b2206,uVar11,lVar12);
  }
  uVar11 = 0;
LAB_180080c88:
  iVar6 = _Mtx_unlock(lVar2);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  iVar6 = _Mtx_unlock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  return uVar11;
}

