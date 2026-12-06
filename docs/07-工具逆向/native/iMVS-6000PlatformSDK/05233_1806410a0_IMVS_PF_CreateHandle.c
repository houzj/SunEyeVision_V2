
/* WARNING: Type propagation algorithm not settling */

undefined8 IMVS_PF_CreateHandle(longlong *param_1)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  longlong *plVar5;
  longlong lVar6;
  int local_48;
  int local_44;
  int local_40 [4];
  undefined1 local_30 [24];
  
  local_40[2] = -2;
  local_40[3] = -1;
                    /* 0x6410a0  545  IMVS_PF_CreateHandle */
  if (((param_1 == (longlong *)0x0) ||
      (plVar5 = (longlong *)FUN_180645280(), plVar5 == (longlong *)0x0)) ||
     (lVar6 = FUN_180645310(plVar5), lVar6 == 0)) {
    uVar4 = 0xe0000001;
  }
  else {
    for (puVar1 = *(undefined8 **)*plVar5; puVar1 != (undefined8 *)*plVar5;
        puVar1 = (undefined8 *)*puVar1) {
      if (puVar1[2] == lVar6) {
        lVar2 = puVar1[3];
        if (lVar2 != 0) {
          FUN_180001070(local_30,lVar2);
          puVar1 = (undefined8 *)*plVar5;
          puVar3 = (undefined8 *)*puVar1;
          goto joined_r0x00018064113c;
        }
        break;
      }
    }
    uVar4 = 0xe0000006;
  }
  return uVar4;
joined_r0x00018064113c:
  if (puVar3 == puVar1) {
LAB_180641214:
    local_40[1] = 0xe0000006;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_40 + 1,(ThrowInfo *)&DAT_180c23cc0);
  }
  if (puVar3[3] == lVar2) {
    lVar2 = puVar3[2];
    if ((lVar2 != 0) && (lVar2 == lVar6)) {
      FUN_1806224d0(puVar1,0);
      local_48 = FUN_180621970(lVar2);
      if (local_48 != 0) {
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(&local_48,(ThrowInfo *)&DAT_180c23cc0);
      }
      local_44 = FUN_180630d20(lVar2);
      if (local_44 == 0) {
        local_40[0] = FUN_1806165e0(lVar2,*(undefined4 *)(lVar2 + 0x350),0);
        if (local_40[0] == 0) {
          *param_1 = lVar6;
          FUN_1800010b0(local_30);
          return 0;
        }
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_40,(ThrowInfo *)&DAT_180c23cc0);
      }
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(&local_44,(ThrowInfo *)&DAT_180c23cc0);
    }
    goto LAB_180641214;
  }
  puVar3 = (undefined8 *)*puVar3;
  goto joined_r0x00018064113c;
}

