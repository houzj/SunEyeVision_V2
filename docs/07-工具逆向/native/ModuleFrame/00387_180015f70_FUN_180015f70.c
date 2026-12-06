
/* WARNING: Removing unreachable block (ram,0x0001800160a5) */

void FUN_180015f70(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  void *_Buf2;
  ulonglong uVar7;
  int iVar8;
  undefined8 *puVar9;
  ulonglong _Size;
  char *local_res10;
  int local_88;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined **local_68 [3];
  undefined **local_50 [3];
  
  _Buf2 = (void *)*param_2;
  uVar7 = param_2[1];
  local_78 = *(undefined8 *)(param_1 + 0x20);
  uStack_70 = *(undefined8 *)(param_1 + 0x28);
  FUN_1800178e0(param_1 + 0x38,&local_78,param_3,param_4,0xfffffffffffffffe);
  puVar9 = *(undefined8 **)(param_1 + 0x38);
  puVar1 = puVar9 + (ulonglong)*(uint *)(param_1 + 0x40) * 5;
  if (puVar9 != puVar1) {
    do {
      uVar3 = puVar9[1];
      _Size = uVar7;
      if (uVar3 < uVar7) {
        _Size = uVar3;
      }
      if ((_Size == 0) || (iVar8 = memcmp((void *)*puVar9,_Buf2,_Size), iVar8 == 0)) {
        if (uVar3 != uVar7) {
          iVar8 = 1;
          if (uVar3 < uVar7) {
            iVar8 = -1;
          }
          if (iVar8 != 0) goto LAB_180016022;
        }
        uVar4 = *(undefined4 *)((longlong)puVar9 + 0x14);
        uVar5 = *(undefined4 *)(puVar9 + 3);
        uVar6 = *(undefined4 *)((longlong)puVar9 + 0x1c);
        uVar2 = puVar9[4];
        local_88 = (int)uVar2;
        if (local_88 != 0) {
          *(undefined4 *)(param_1 + 0x48) = *(undefined4 *)(puVar9 + 2);
          *(undefined4 *)(param_1 + 0x4c) = uVar4;
          *(undefined4 *)(param_1 + 0x50) = uVar5;
          *(undefined4 *)(param_1 + 0x54) = uVar6;
          *(undefined8 *)(param_1 + 0x58) = uVar2;
          return;
        }
        break;
      }
LAB_180016022:
      puVar9 = puVar9 + 5;
    } while (puVar9 != puVar1);
  }
  local_res10 = "argument not found";
  std::exception::exception((exception *)local_68,&local_res10);
  local_68[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_50,(exception *)local_68);
  local_50[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_50,(ThrowInfo *)&DAT_1802a03a0);
}

