
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d3fb0(longlong param_1,undefined1 *param_2,char param_3)

{
  undefined8 uVar1;
  undefined *puVar2;
  undefined1 auStack_e8 [32];
  undefined1 auStack_c8 [4];
  undefined4 uStack_c4;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 auStack_98 [3];
  ulonglong uStack_80;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_c4 = 0;
  if (*(char *)(param_1 + 0x80) == '\0') {
    auStack_c8[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_98,3,&UNK_1807655f8,0x692);
    uStack_c4 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_180765758);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180765780);
    func_0x0001806e5630(auStack_c8,uVar1);
    FUN_1806e55d0(auStack_98);
  }
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_1 + 0x3c) * 4)) {
  case 1:
    FUN_180701630(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 2:
    FUN_180701720(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 3:
    FUN_1807016b0(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 4:
    FUN_1807017b0(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 5:
    FUN_180701530(param_2,*(undefined8 *)(param_1 + 0x88));
    break;
  case 6:
    FUN_1807015b0(param_2,*(undefined4 *)(param_1 + 0x88));
    break;
  case 7:
    puVar2 = &UNK_1807c90a0;
    if (*(char *)(param_1 + 0x88) != '\0') {
      puVar2 = &UNK_1807c90a8;
    }
    FUN_180577d30(param_2,puVar2);
    break;
  case 8:
    uVar1 = **(undefined8 **)(param_1 + 0x88);
    goto code_r0x0001806d41d3;
  case 9:
    if (param_3 != '\0') {
      uVar1 = FUN_180700a50(auStack_98,*(undefined8 *)(param_1 + 0x88));
      uVar1 = FUN_180596dd0(&uStack_b8,&UNK_1807ec9e8,uVar1);
      FUN_180583260(param_2,uVar1,&UNK_1807ec9e8);
      if (0xf < uStack_a0) {
        func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
      }
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
      if (0xf < uStack_80) {
        func_0x000180745cac(auStack_98[0]);
      }
      break;
    }
    uVar1 = *(undefined8 *)(param_1 + 0x88);
    if (*(int *)(param_1 + 0x3c) == 0xc) {
      FUN_180700a50(param_2,uVar1);
      break;
    }
code_r0x0001806d41d3:
    FUN_180577cd0(param_2,uVar1);
    break;
  case 10:
    auStack_c8[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_60,2,&UNK_1807655f8,0x6b8);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180765798);
    func_0x0001806e5630(auStack_c8,uVar1);
    FUN_1806e55d0(auStack_60);
  default:
    auStack_c8[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_60,3,&UNK_1807655f8,0x6bb);
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807657c0);
    func_0x0001806e5630(auStack_c8,uVar1);
    FUN_1806e55d0(auStack_60);
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180577de0(param_2,&UNK_1807c90ad,0);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_e8);
  return;
}

