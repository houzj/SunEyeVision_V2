
/* WARNING: Removing unreachable block (ram,0x000180017b85) */

void FUN_180017a50(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  undefined8 *puVar5;
  ulonglong _Size;
  undefined1 local_res10 [8];
  char *local_res18;
  void *_Buf2;
  ulonglong uVar6;
  int local_b8;
  undefined **local_a8 [3];
  undefined8 local_90;
  undefined8 uStack_88;
  undefined **local_80 [3];
  undefined8 local_68;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined8 local_48;
  
  local_68 = 0xfffffffffffffffe;
  _Buf2 = (void *)*param_2;
  uVar6 = param_2[1];
  lVar2 = param_1[1];
  local_90 = *(undefined8 *)(lVar2 + 0x20);
  uStack_88 = *(undefined8 *)(lVar2 + 0x28);
  FUN_1800178e0((longlong *)(lVar2 + 0x38),&local_90);
  puVar5 = *(undefined8 **)(lVar2 + 0x38);
  puVar1 = puVar5 + (ulonglong)*(uint *)(lVar2 + 0x40) * 5;
  if (puVar5 != puVar1) {
    do {
      uVar3 = puVar5[1];
      _Size = uVar6;
      if (uVar3 < uVar6) {
        _Size = uVar3;
      }
      if ((_Size == 0) || (iVar4 = memcmp((void *)*puVar5,_Buf2,_Size), iVar4 == 0)) {
        if (uVar3 != uVar6) {
          iVar4 = 1;
          if (uVar3 < uVar6) {
            iVar4 = -1;
          }
          if (iVar4 != 0) goto LAB_180017b02;
        }
        local_58 = *(undefined4 *)(puVar5 + 2);
        uStack_54 = *(undefined4 *)((longlong)puVar5 + 0x14);
        uStack_50 = *(undefined4 *)(puVar5 + 3);
        uStack_4c = *(undefined4 *)((longlong)puVar5 + 0x1c);
        local_48 = puVar5[4];
        local_b8 = (int)local_48;
        if (local_b8 != 0) {
          FUN_180017820(*param_1 + 0xc,&local_58,local_res10,param_4,puVar5[2],puVar5[3]);
          return;
        }
        break;
      }
LAB_180017b02:
      puVar5 = puVar5 + 5;
    } while (puVar5 != puVar1);
  }
  local_res18 = "argument not found";
  std::exception::exception((exception *)local_a8,&local_res18);
  local_a8[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_80,(exception *)local_a8);
  local_80[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_80,(ThrowInfo *)&DAT_1802a03a0);
}

