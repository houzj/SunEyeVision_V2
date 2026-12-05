
/* WARNING: Removing unreachable block (ram,0x000180149d3d) */
/* WARNING: Removing unreachable block (ram,0x000180149e2f) */

ushort * FUN_180149c40(ushort *param_1,ushort *param_2,longlong *param_3)

{
  ushort uVar1;
  undefined4 uVar2;
  longlong lVar3;
  ushort *puVar4;
  ushort *local_res8;
  undefined8 local_f8;
  undefined8 uStack_f0;
  char *local_e8;
  undefined **local_e0 [3];
  undefined **local_c8 [3];
  undefined4 local_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined8 local_a0;
  undefined **local_98 [3];
  undefined8 local_80;
  undefined **local_78 [4];
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  int iStack_4c;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 local_38;
  
  local_80 = 0xfffffffffffffffe;
  uVar1 = *param_1;
  local_res8 = param_1;
  if ((uVar1 == 0x7d) || (uVar1 == 0x3a)) {
    lVar3 = *param_3;
    uVar2 = FUN_1800170d0(lVar3);
    FUN_180017280(lVar3,&local_48,uVar2);
    local_b0 = local_48;
    uStack_ac = uStack_44;
    uStack_a8 = uStack_40;
    uStack_a4 = uStack_3c;
    local_a0 = local_38;
  }
  else {
    if (9 < (ushort)(uVar1 - 0x30)) {
      if ((0x39 < (ushort)(uVar1 - 0x41)) ||
         (puVar4 = param_1,
         (0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) {
        local_f8 = "invalid format string";
        std::exception::exception((exception *)local_c8,(char **)&local_f8);
        local_c8[0] = fmt::v5::format_error::vftable;
        std::exception::exception((exception *)local_78,(exception *)local_c8);
        local_78[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_78,(ThrowInfo *)&DAT_1802a03a0);
      }
      while (puVar4 = puVar4 + 1, puVar4 != param_2) {
        uVar1 = *puVar4;
        if (((0x39 < (ushort)(uVar1 - 0x41)) ||
            ((0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) &&
           ((uVar1 < 0x30 || (0x39 < uVar1)))) break;
      }
      lVar3 = (longlong)puVar4 - (longlong)param_1 >> 1;
      local_f8._0_4_ = SUB84(param_1,0);
      local_f8._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_f0._0_4_ = (undefined4)lVar3;
      uStack_f0._4_4_ = (int)((longlong)puVar4 - (longlong)param_1 >> 0x21);
      local_58 = (undefined4)local_f8;
      uStack_54 = local_f8._4_4_;
      uStack_50 = (undefined4)uStack_f0;
      iStack_4c = uStack_f0._4_4_;
      local_f8 = (char *)param_1;
      uStack_f0 = lVar3;
      FUN_180149b40(*param_3,&local_58);
      return puVar4;
    }
    uVar2 = FUN_180149a50(&local_res8);
    param_1 = local_res8;
    if ((local_res8 == param_2) || ((*local_res8 != 0x7d && (*local_res8 != 0x3a)))) {
      local_e8 = "invalid format string";
      std::exception::exception((exception *)local_e0,&local_e8);
      local_e0[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_98,(exception *)local_e0);
      local_98[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_98,(ThrowInfo *)&DAT_1802a03a0);
    }
    lVar3 = *param_3;
    FUN_180017160(lVar3);
    FUN_180017280(lVar3,&local_b0,uVar2);
  }
  *(undefined4 *)(lVar3 + 0x48) = local_b0;
  *(undefined4 *)(lVar3 + 0x4c) = uStack_ac;
  *(undefined4 *)(lVar3 + 0x50) = uStack_a8;
  *(undefined4 *)(lVar3 + 0x54) = uStack_a4;
  *(undefined8 *)(lVar3 + 0x58) = local_a0;
  return param_1;
}

