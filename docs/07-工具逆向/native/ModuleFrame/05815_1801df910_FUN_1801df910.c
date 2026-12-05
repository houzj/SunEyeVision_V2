
undefined8
FUN_1801df910(longlong param_1,undefined4 param_2,byte param_3,undefined1 param_4,undefined8 param_5
             )

{
  longlong lVar1;
  undefined8 uVar2;
  longlong local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  undefined4 local_30 [2];
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 local_18;
  
  local_48 = 0;
  uStack_40 = 0;
  local_38 = 0;
  local_28 = 0;
  uStack_24 = 0;
  uStack_20 = 0;
  uStack_1c = 0;
  local_18 = 0;
  local_30[0] = param_2;
  lVar1 = FUN_1801dc3c0(0,local_30);
  FUN_1801dc6c0(param_1,&local_48,0,lVar1 + 0x20,lVar1);
  lVar1 = local_48;
  *(undefined8 *)(local_48 + 0x38) = param_5;
  if ((char)uStack_40 != '\0') {
    *(undefined1 *)(local_48 + 0x31) = 1;
    *(byte *)(local_48 + 0x30) = param_3;
    *(undefined1 *)(local_48 + 0x33) = param_4;
    switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)param_3 * 4)) {
    case 1:
    case 8:
      uVar2 = FUN_1801dbcc0(*(undefined8 *)(param_1 + 0x10));
      break;
    case 2:
      uVar2 = FUN_1801dbdc0(*(undefined8 *)(param_1 + 0x10));
      break;
    case 3:
      uVar2 = FUN_1801dbd00(*(undefined8 *)(param_1 + 0x10));
      break;
    case 4:
      uVar2 = FUN_1801dbe00(*(undefined8 *)(param_1 + 0x10));
      break;
    case 5:
      uVar2 = FUN_1801dbd80(*(undefined8 *)(param_1 + 0x10));
      break;
    case 6:
      uVar2 = FUN_1801dbd40(*(undefined8 *)(param_1 + 0x10));
      break;
    case 7:
      uVar2 = FUN_1801dbe40(*(undefined8 *)(param_1 + 0x10));
      break;
    case 9:
      uVar2 = FUN_1801dbe80(*(undefined8 *)(param_1 + 0x10));
      break;
    case 10:
      uVar2 = FUN_1801d9fc0(*(undefined8 *)(param_1 + 0x10));
      break;
    default:
      goto switchD_1801df9c6_default;
    }
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
  }
switchD_1801df9c6_default:
  return *(undefined8 *)(lVar1 + 0x28);
}

