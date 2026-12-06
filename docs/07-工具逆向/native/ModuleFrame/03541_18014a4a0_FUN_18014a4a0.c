
/* WARNING: Removing unreachable block (ram,0x00018014a5ba) */
/* WARNING: Removing unreachable block (ram,0x00018014a6b0) */

ushort * FUN_18014a4a0(ushort *param_1,ushort *param_2,longlong *param_3)

{
  ushort uVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  ushort *puVar7;
  undefined1 *puVar8;
  ushort *local_res8;
  undefined1 local_148;
  undefined1 local_147 [15];
  undefined8 local_138;
  undefined8 uStack_130;
  char *local_128;
  undefined **local_120 [3];
  undefined **local_108 [4];
  undefined4 local_e8;
  undefined4 uStack_e4;
  undefined4 uStack_e0;
  undefined4 uStack_dc;
  undefined8 local_d8;
  undefined **local_c8 [3];
  undefined8 local_b0;
  undefined **local_a8 [4];
  undefined4 local_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  int iStack_7c;
  undefined4 local_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined8 local_68;
  undefined4 local_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined8 local_50;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 local_38;
  
  local_b0 = 0xfffffffffffffffe;
  uVar1 = *param_1;
  local_res8 = param_1;
  if ((uVar1 == 0x7d) || (uVar1 == 0x3a)) {
    puVar2 = (undefined8 *)*param_3;
    uVar5 = puVar2[1];
    uVar3 = FUN_1800170d0(uVar5);
    FUN_180017280(uVar5,&local_78,uVar3);
    local_48 = local_78;
    uStack_44 = uStack_74;
    uStack_40 = uStack_70;
    uStack_3c = uStack_6c;
    local_38 = local_68;
    puVar8 = &local_148;
    puVar6 = &local_48;
    uVar5 = *puVar2;
  }
  else {
    if (9 < (ushort)(uVar1 - 0x30)) {
      if ((0x39 < (ushort)(uVar1 - 0x41)) ||
         (puVar7 = param_1,
         (0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) {
        local_138 = "invalid format string";
        std::exception::exception((exception *)local_108,(char **)&local_138);
        local_108[0] = fmt::v5::format_error::vftable;
        std::exception::exception((exception *)local_a8,(exception *)local_108);
        local_a8[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_a8,(ThrowInfo *)&DAT_1802a03a0);
      }
      while (puVar7 = puVar7 + 1, puVar7 != param_2) {
        uVar1 = *puVar7;
        if (((0x39 < (ushort)(uVar1 - 0x41)) ||
            ((0x3ffffff43ffffffU >> ((ulonglong)(ushort)(uVar1 - 0x41) & 0x3f) & 1) == 0)) &&
           ((uVar1 < 0x30 || (0x39 < uVar1)))) break;
      }
      lVar4 = (longlong)puVar7 - (longlong)param_1 >> 1;
      local_138._0_4_ = SUB84(param_1,0);
      local_138._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      uStack_130._0_4_ = (undefined4)lVar4;
      uStack_130._4_4_ = (int)((longlong)puVar7 - (longlong)param_1 >> 0x21);
      local_88 = (undefined4)local_138;
      uStack_84 = local_138._4_4_;
      uStack_80 = (undefined4)uStack_130;
      iStack_7c = uStack_130._4_4_;
      local_138 = (char *)param_1;
      uStack_130 = lVar4;
      FUN_18014a3b0(*param_3,&local_88);
      return puVar7;
    }
    uVar3 = FUN_180149a50(&local_res8);
    param_1 = local_res8;
    if ((local_res8 == param_2) || ((*local_res8 != 0x7d && (*local_res8 != 0x3a)))) {
      local_128 = "invalid format string";
      std::exception::exception((exception *)local_120,&local_128);
      local_120[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_c8,(exception *)local_120);
      local_c8[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_c8,(ThrowInfo *)&DAT_1802a03a0);
    }
    puVar2 = (undefined8 *)*param_3;
    FUN_180017160(puVar2[1]);
    FUN_180017280(puVar2[1],&local_60,uVar3);
    local_e8 = local_60;
    uStack_e4 = uStack_5c;
    uStack_e0 = uStack_58;
    uStack_dc = uStack_54;
    local_d8 = local_50;
    puVar8 = local_147;
    puVar6 = &local_e8;
    uVar5 = *puVar2;
  }
  FUN_18014a2f0(uVar5,puVar6,puVar8);
  return param_1;
}

