
/* WARNING: Removing unreachable block (ram,0x00018014b1c3) */
/* WARNING: Removing unreachable block (ram,0x00018014b226) */

ushort * FUN_18014afe0(ushort *param_1,ushort *param_2,longlong *param_3)

{
  char cVar1;
  ushort uVar2;
  undefined4 uVar3;
  ushort *puVar4;
  ushort *local_res8;
  char *local_98;
  longlong *local_90;
  char *local_88;
  undefined **local_80 [3];
  undefined **local_68 [3];
  undefined8 local_50;
  undefined **local_48 [3];
  undefined **local_30 [3];
  
  local_50 = 0xfffffffffffffffe;
  if (*param_1 == 0x7d) {
    return param_1;
  }
  puVar4 = (ushort *)FUN_180149f60();
  if (puVar4 == param_2) {
    return puVar4;
  }
  cVar1 = (char)*puVar4;
  if (cVar1 == ' ') {
    FUN_180016510(param_3);
    *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 1;
LAB_18014b065:
    puVar4 = puVar4 + 1;
  }
  else {
    if (cVar1 == '+') {
      FUN_180016510(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 3;
      goto LAB_18014b065;
    }
    if (cVar1 == '-') {
      FUN_180016510(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 4;
      goto LAB_18014b065;
    }
  }
  if (puVar4 != param_2) {
    if (*puVar4 == 0x23) {
      FUN_1800165b0(param_3);
      *(byte *)(*param_3 + 0x10) = *(byte *)(*param_3 + 0x10) | 8;
      puVar4 = puVar4 + 1;
      if (puVar4 == param_2) {
        return puVar4;
      }
    }
    if (*puVar4 == 0x30) {
      FUN_1800165b0(param_3);
      *(undefined4 *)(*param_3 + 8) = 4;
      *(undefined2 *)(*param_3 + 4) = 0x30;
      puVar4 = puVar4 + 1;
      if (puVar4 == param_2) {
        return puVar4;
      }
    }
    puVar4 = (ushort *)FUN_18014a720(puVar4,param_2,param_3);
    if (puVar4 != param_2) {
      if (*puVar4 == 0x2e) {
        local_res8 = puVar4 + 1;
        if (local_res8 == param_2) {
LAB_18014b1d3:
          local_98 = "missing precision specifier";
          std::exception::exception((exception *)local_80,&local_98);
          local_80[0] = fmt::v5::format_error::vftable;
          std::exception::exception((exception *)local_30,(exception *)local_80);
          local_30[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_30,(ThrowInfo *)&DAT_1802a03a0);
        }
        if (*local_res8 - 0x30 < 10) {
          uVar3 = FUN_180149a50(&local_res8,param_2);
          *(undefined4 *)(*param_3 + 0xc) = uVar3;
        }
        else {
          if (*local_res8 != 0x7b) goto LAB_18014b1d3;
          local_res8 = puVar4 + 2;
          if (((local_res8 == param_2) ||
              (local_90 = param_3,
              local_res8 = (ushort *)FUN_18014ad60(local_res8,param_2,&local_90),
              local_res8 == param_2)) ||
             (uVar2 = *local_res8, local_res8 = local_res8 + 1, uVar2 != 0x7d)) {
            local_88 = "invalid format string";
            std::exception::exception((exception *)local_68,&local_88);
            local_68[0] = fmt::v5::format_error::vftable;
            std::exception::exception((exception *)local_48,(exception *)local_68);
            local_48[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_48,(ThrowInfo *)&DAT_1802a03a0);
          }
        }
        puVar4 = local_res8;
        FUN_180017e60(param_3);
      }
      if ((puVar4 != param_2) && (uVar2 = *puVar4, uVar2 != 0x7d)) {
        puVar4 = puVar4 + 1;
        *(char *)(*param_3 + 0x11) = (char)uVar2;
      }
    }
  }
  return puVar4;
}

