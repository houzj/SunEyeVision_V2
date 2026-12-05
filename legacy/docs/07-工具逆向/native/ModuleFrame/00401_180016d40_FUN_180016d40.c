
/* WARNING: Removing unreachable block (ram,0x000180016e54) */
/* WARNING: Removing unreachable block (ram,0x000180016f42) */

char * FUN_180016d40(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined4 *puVar5;
  char *pcVar6;
  undefined1 *puVar7;
  char *local_res8;
  undefined1 local_148;
  undefined1 local_147 [15];
  undefined8 local_138;
  longlong lStack_130;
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
  longlong lStack_80;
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
  cVar1 = *param_1;
  local_res8 = param_1;
  if ((cVar1 == '}') || (cVar1 == ':')) {
    puVar2 = (undefined8 *)*param_3;
    uVar4 = puVar2[1];
    uVar3 = FUN_1800170d0(uVar4);
    FUN_180017280(uVar4,&local_78,uVar3);
    local_48 = local_78;
    uStack_44 = uStack_74;
    uStack_40 = uStack_70;
    uStack_3c = uStack_6c;
    local_38 = local_68;
    puVar7 = &local_148;
    puVar5 = &local_48;
    uVar4 = *puVar2;
  }
  else {
    if (9 < (byte)(cVar1 - 0x30U)) {
      if ((0x39 < (byte)(cVar1 + 0xbfU)) ||
         (pcVar6 = param_1,
         (0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) {
        local_138 = "invalid format string";
        std::exception::exception((exception *)local_108,(char **)&local_138);
        local_108[0] = fmt::v5::format_error::vftable;
        std::exception::exception((exception *)local_a8,(exception *)local_108);
        local_a8[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_a8,(ThrowInfo *)&DAT_1802a03a0);
      }
      while (pcVar6 = pcVar6 + 1, pcVar6 != param_2) {
        cVar1 = *pcVar6;
        if (((0x39 < (byte)(cVar1 + 0xbfU)) ||
            ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) &&
           ((cVar1 < '0' || ('9' < cVar1)))) break;
      }
      lStack_130 = (longlong)pcVar6 - (longlong)param_1;
      local_138._0_4_ = SUB84(param_1,0);
      local_138._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      local_88 = (undefined4)local_138;
      uStack_84 = local_138._4_4_;
      local_138 = param_1;
      lStack_80 = lStack_130;
      FUN_180016bc0(*param_3,&local_88);
      return pcVar6;
    }
    uVar3 = FUN_180015e80(&local_res8);
    param_1 = local_res8;
    if ((local_res8 == param_2) || ((*local_res8 != '}' && (*local_res8 != ':')))) {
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
    puVar7 = local_147;
    puVar5 = &local_e8;
    uVar4 = *puVar2;
  }
  FUN_180016b00(uVar4,puVar5,puVar7);
  return param_1;
}

