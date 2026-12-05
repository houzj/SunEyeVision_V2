
undefined8
FUN_180731b70(longlong param_1,undefined4 param_2,byte param_3,undefined1 param_4,undefined8 param_5
             )

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined4 auStack_30 [2];
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  
  lStack_48 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  uStack_20 = 0;
  uStack_1c = 0;
  uStack_18 = 0;
  auStack_30[0] = param_2;
  lVar1 = FUN_18072e5c0(0,auStack_30);
  FUN_18072e8c0(param_1,&lStack_48,0,lVar1 + 0x20,lVar1);
  lVar1 = lStack_48;
  *(undefined8 *)(lStack_48 + 0x38) = param_5;
  if ((char)uStack_40 != '\0') {
    *(undefined1 *)(lStack_48 + 0x31) = 1;
    *(byte *)(lStack_48 + 0x30) = param_3;
    *(undefined1 *)(lStack_48 + 0x33) = param_4;
    switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)param_3 * 4)) {
    case 1:
    case 8:
      uVar2 = FUN_18072dec0(*(undefined8 *)(param_1 + 0x10));
      break;
    case 2:
      uVar2 = FUN_18072dfc0(*(undefined8 *)(param_1 + 0x10));
      break;
    case 3:
      uVar2 = FUN_18072df00(*(undefined8 *)(param_1 + 0x10));
      break;
    case 4:
      uVar2 = FUN_18072e000(*(undefined8 *)(param_1 + 0x10));
      break;
    case 5:
      uVar2 = FUN_18072df80(*(undefined8 *)(param_1 + 0x10));
      break;
    case 6:
      uVar2 = FUN_18072df40(*(undefined8 *)(param_1 + 0x10));
      break;
    case 7:
      uVar2 = FUN_18072e040(*(undefined8 *)(param_1 + 0x10));
      break;
    case 9:
      uVar2 = FUN_18072e080(*(undefined8 *)(param_1 + 0x10));
      break;
    case 10:
      uVar2 = FUN_18072bbf0(*(undefined8 *)(param_1 + 0x10));
      break;
    default:
      goto code_r0x000180731c8d;
    }
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
  }
code_r0x000180731c8d:
  return *(undefined8 *)(lVar1 + 0x28);
}

