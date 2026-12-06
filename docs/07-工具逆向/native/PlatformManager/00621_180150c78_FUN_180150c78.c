
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150c78(longlong param_1,int param_2,char param_3,int *param_4)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined1 uVar5;
  undefined8 uVar6;
  undefined1 uVar7;
  undefined8 uVar8;
  undefined1 auStack_98 [32];
  uint *puStack_78;
  undefined4 uStack_68;
  uint uStack_64;
  undefined4 uStack_60;
  short asStack_58 [4];
  undefined2 uStack_50;
  ulonglong uStack_40;
  
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (*param_4 != 0) goto code_r0x000180150dc5;
  if (param_2 == 0) {
    uVar4 = 1;
code_r0x000180150cb6:
    uVar6 = 0xffff;
    uVar7 = 0;
  }
  else {
    uVar4 = 0;
    if (param_2 != 1) goto code_r0x000180150cb6;
    uVar6 = 0;
    uVar7 = 1;
  }
  uStack_68 = uVar4;
  uVar8 = uVar6;
  uVar5 = uVar7;
  if (param_3 == '\0') {
    uStack_68 = 1;
    uVar8 = 0;
    uVar5 = 1;
  }
  do {
    uVar2 = uStack_68;
    iVar1 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),asStack_58);
    if (iVar1 == 0) break;
    puStack_78._0_1_ = (char)uVar2;
    uVar2 = FUN_1801509c0(asStack_58,0,(char)uVar4,0);
    puStack_78 = (uint *)CONCAT71(puStack_78._1_7_,uVar5);
    uStack_60 = uVar2;
    uVar3 = FUN_1801509c0(asStack_58,uVar6,uVar7,uVar8);
    puStack_78 = &uStack_64;
    iVar1 = FillConsoleOutputCharacterW
                      (*(undefined8 *)(param_1 + 0xd8),0x20,
                       (((int)(short)((uint)uVar3 >> 0x10) - (int)uStack_60._2_2_) *
                        (int)asStack_58[0] - (int)(short)uVar2) + 1 + (int)(short)uVar3);
    if (iVar1 != 0) {
      puStack_78 = &uStack_64;
      iVar1 = FillConsoleOutputAttribute(*(undefined8 *)(param_1 + 0xd8),uStack_50,uStack_64);
      if (iVar1 != 0) goto code_r0x000180150dc5;
    }
    iVar1 = GetLastError();
  } while (iVar1 == 0x57);
  iVar1 = GetLastError();
  *param_4 = iVar1;
code_r0x000180150dc5:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

