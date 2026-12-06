
undefined2 * FUN_1800b78e0(longlong param_1,undefined2 *param_2,int param_3)

{
  ulonglong *puVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong lVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *local_res8;
  undefined4 uVar9;
  undefined8 uVar10;
  
  uVar10 = 0xfffffffffffffffe;
  uVar9 = 0;
  iVar5 = _Mtx_lock(param_1 + 0x38);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x18);
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  local_res8 = puVar3;
  puVar7 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar7 + 4) < param_3) {
      puVar6 = (undefined8 *)puVar7[2];
      puVar7 = local_res8;
    }
    else {
      puVar6 = (undefined8 *)*puVar7;
    }
    local_res8 = puVar7;
    puVar7 = puVar6;
    cVar2 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((local_res8 == puVar3) || (param_3 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar3;
  }
  if (local_res8 != puVar3) {
    puVar3 = *(undefined8 **)(param_1 + 8);
    puVar7 = puVar3;
    if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
      puVar6 = (undefined8 *)puVar3[1];
      do {
        if ((ulonglong)puVar6[4] < (ulonglong)local_res8[5]) {
          puVar8 = (undefined8 *)puVar6[2];
        }
        else {
          puVar8 = (undefined8 *)*puVar6;
          puVar7 = puVar6;
        }
        puVar6 = puVar8;
      } while (*(char *)((longlong)puVar8 + 0x19) == '\0');
    }
    if ((puVar7 == puVar3) ||
       (puVar1 = local_res8 + 5, local_res8 = puVar7, *puVar1 < (ulonglong)puVar7[4])) {
      local_res8 = puVar3;
    }
    if (local_res8 != *(undefined8 **)(param_1 + 8)) {
      lVar4 = local_res8[5];
      *(undefined8 *)(param_2 + 0xc) = 7;
      *(undefined8 *)(param_2 + 8) = 0;
      *param_2 = 0;
      FUN_18003efa0(param_2,lVar4 + 0x20,0,0xffffffffffffffff,uVar9,uVar10);
      goto LAB_1800b7a1c;
    }
  }
  *(undefined8 *)(param_2 + 0xc) = 7;
  *(undefined8 *)(param_2 + 8) = 0;
  *param_2 = 0;
  FUN_18003f2e0(param_2,&DAT_18021eee0,0);
LAB_1800b7a1c:
  iVar5 = _Mtx_unlock(param_1 + 0x38);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return param_2;
}

