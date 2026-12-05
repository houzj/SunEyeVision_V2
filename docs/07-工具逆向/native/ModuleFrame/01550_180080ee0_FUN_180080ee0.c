
undefined8 FUN_180080ee0(longlong param_1,longlong param_2)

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
  undefined8 uVar11;
  undefined8 *local_res8;
  longlong local_res10;
  longlong local_res18;
  longlong local_res20;
  undefined1 local_40 [24];
  
  lVar1 = param_1 + 0x18;
  local_res10 = param_2;
  local_res18 = lVar1;
  iVar6 = _Mtx_lock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  lVar2 = param_1 + 0x10;
  local_res20 = lVar2;
  iVar6 = _Mtx_lock(lVar2);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  lVar7 = FUN_180081c40(param_1 + 0x70,&local_res10);
  lVar3 = *(longlong *)(param_1 + 0x80);
  puVar10 = *(undefined8 **)(lVar3 + lVar7 * 0x10);
  puVar4 = *(undefined8 **)(param_1 + 0x70);
  while( true ) {
    puVar8 = puVar4;
    if (*(undefined8 **)(lVar3 + lVar7 * 0x10) != puVar4) {
      puVar8 = (undefined8 *)**(undefined8 **)(lVar3 + lVar7 * 0x10 + 8);
    }
    puVar9 = puVar4;
    puVar5 = local_res8;
    if ((puVar10 == puVar8) || (puVar9 = puVar10, puVar5 = puVar10, param_2 == puVar10[2])) break;
    puVar10 = (undefined8 *)*puVar10;
  }
  local_res8 = puVar5;
  if (puVar9 == *(undefined8 **)(param_1 + 0x70)) {
    FUN_1800822b0(param_1 + 0xb0,local_40,&local_res10,DAT_1802b2206);
    uVar11 = 0;
  }
  else {
    lVar7 = FUN_180081c40(param_1 + 0x70,&local_res10);
    lVar3 = *(longlong *)(param_1 + 0x80);
    local_res8 = *(undefined8 **)(lVar3 + lVar7 * 0x10);
    puVar10 = *(undefined8 **)(param_1 + 0x70);
    puVar4 = *(undefined8 **)(lVar3 + lVar7 * 0x10);
    lVar3 = lVar3 + lVar7 * 0x10;
    while( true ) {
      puVar8 = puVar10;
      if (puVar4 != puVar10) {
        puVar8 = (undefined8 *)**(undefined8 **)(lVar3 + 8);
      }
      if (local_res8 == puVar8) goto LAB_180081026;
      puVar8 = local_res8;
      if (local_res8[2] == param_2) break;
      local_res8 = (undefined8 *)*local_res8;
    }
    while( true ) {
      puVar9 = puVar10;
      if (puVar4 != puVar10) {
        puVar9 = (undefined8 *)**(undefined8 **)(lVar3 + 8);
      }
      if ((puVar8 == puVar9) || (param_2 != puVar8[2])) break;
      puVar8 = (undefined8 *)*puVar8;
    }
    if (local_res8 == puVar8) {
LAB_180081026:
      local_res8 = puVar10;
      puVar8 = puVar10;
    }
    FUN_180081b40(param_1 + 0x70,&local_res8,local_res8,puVar8);
    FUN_180081320(param_1,param_2);
    uVar11 = 1;
  }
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

