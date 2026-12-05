
/* WARNING: Removing unreachable block (ram,0x00018014e3e0) */

undefined8 * FUN_18014e310(undefined8 *param_1,undefined8 *param_2,undefined2 param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined2 local_res20 [4];
  char *local_68;
  undefined8 local_60;
  undefined **local_58 [3];
  undefined **local_40 [3];
  
  local_60 = 0xfffffffffffffffe;
  lVar2 = param_1[2];
  if (lVar2 == 0) {
    puVar3 = (undefined8 *)*param_1;
  }
  else {
    if ((*(char *)(lVar2 + 0x11) == '\0') || (*(char *)(lVar2 + 0x11) == 'c')) {
      if ((*(int *)(lVar2 + 8) == 4) || (*(char *)(lVar2 + 0x10) != '\0')) {
        local_68 = "invalid format specifier for char";
        std::exception::exception((exception *)local_58,&local_68);
        local_58[0] = fmt::v5::format_error::vftable;
        std::exception::exception((exception *)local_40,(exception *)local_58);
        local_40[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_40,(ThrowInfo *)&DAT_1802a03a0);
      }
      local_60 = 0xfffffffffffffffe;
      if (param_1[2] != 0) {
        local_res20[0] = param_3;
        FUN_18014def0(param_1,param_1[2],local_res20);
        goto LAB_18014e437;
      }
    }
    else if (lVar2 != 0) {
      FUN_18014e290(param_1,param_3,lVar2);
      goto LAB_18014e437;
    }
    puVar3 = (undefined8 *)*param_1;
  }
  local_60 = 0xfffffffffffffffe;
  lVar2 = puVar3[2];
  uVar1 = lVar2 + 1;
  if ((ulonglong)puVar3[3] < uVar1) {
    (**(code **)*puVar3)(puVar3,uVar1);
  }
  puVar3[2] = uVar1;
  *(undefined2 *)(puVar3[1] + lVar2 * 2) = param_3;
LAB_18014e437:
  *param_2 = *param_1;
  return param_2;
}

