
/* WARNING: Removing unreachable block (ram,0x0001800161d7) */
/* WARNING: Removing unreachable block (ram,0x0001800162b9) */

char * FUN_1800160e0(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  undefined4 uVar2;
  char *pcVar3;
  longlong lVar4;
  char *local_res8;
  undefined8 local_f8;
  longlong lStack_f0;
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
  longlong lStack_50;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 local_38;
  
  local_80 = 0xfffffffffffffffe;
  cVar1 = *param_1;
  local_res8 = param_1;
  if ((cVar1 == '}') || (cVar1 == ':')) {
    lVar4 = *param_3;
    uVar2 = FUN_1800170d0(lVar4);
    FUN_180017280(lVar4,&local_48,uVar2);
    local_b0 = local_48;
    uStack_ac = uStack_44;
    uStack_a8 = uStack_40;
    uStack_a4 = uStack_3c;
    local_a0 = local_38;
  }
  else {
    if (9 < (byte)(cVar1 - 0x30U)) {
      if ((0x39 < (byte)(cVar1 + 0xbfU)) ||
         (pcVar3 = param_1,
         (0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) {
        local_f8 = "invalid format string";
        std::exception::exception((exception *)local_c8,(char **)&local_f8);
        local_c8[0] = fmt::v5::format_error::vftable;
        std::exception::exception((exception *)local_78,(exception *)local_c8);
        local_78[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_78,(ThrowInfo *)&DAT_1802a03a0);
      }
      while (pcVar3 = pcVar3 + 1, pcVar3 != param_2) {
        cVar1 = *pcVar3;
        if (((0x39 < (byte)(cVar1 + 0xbfU)) ||
            ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) == 0)) &&
           ((cVar1 < '0' || ('9' < cVar1)))) break;
      }
      lStack_f0 = (longlong)pcVar3 - (longlong)param_1;
      local_f8._0_4_ = SUB84(param_1,0);
      local_f8._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
      local_58 = (undefined4)local_f8;
      uStack_54 = local_f8._4_4_;
      local_f8 = param_1;
      lStack_50 = lStack_f0;
      FUN_180015f70(*param_3,&local_58);
      return pcVar3;
    }
    uVar2 = FUN_180015e80(&local_res8);
    param_1 = local_res8;
    if ((local_res8 == param_2) || ((*local_res8 != '}' && (*local_res8 != ':')))) {
      local_e8 = "invalid format string";
      std::exception::exception((exception *)local_e0,&local_e8);
      local_e0[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_98,(exception *)local_e0);
      local_98[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_98,(ThrowInfo *)&DAT_1802a03a0);
    }
    lVar4 = *param_3;
    FUN_180017160(lVar4);
    FUN_180017280(lVar4,&local_b0,uVar2);
  }
  *(undefined4 *)(lVar4 + 0x48) = local_b0;
  *(undefined4 *)(lVar4 + 0x4c) = uStack_ac;
  *(undefined4 *)(lVar4 + 0x50) = uStack_a8;
  *(undefined4 *)(lVar4 + 0x54) = uStack_a4;
  *(undefined8 *)(lVar4 + 0x58) = local_a0;
  return param_1;
}

