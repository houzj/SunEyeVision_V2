
int FUN_180146ce0(longlong param_1,int *param_2,undefined4 param_3)

{
  int iVar1;
  int iVar2;
  ulonglong uStack_88;
  undefined8 uStack_80;
  undefined4 auStack_78 [2];
  int *piStack_70;
  undefined8 *puStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  code *pcStack_50;
  undefined8 *puStack_48;
  undefined8 uStack_40;
  int *piStack_38;
  ulonglong uStack_30;
  undefined8 uStack_28;
  int iStack_1c;
  longlong lStack_18;
  int *piStack_10;
  int iStack_8;
  
  iStack_1c = 0;
  lStack_18 = param_1;
  piStack_10 = param_2;
  iStack_8 = param_3;
  func_0x000180746610(&uStack_30,0,0x10);
  uStack_40 = 0;
  puStack_48 = (undefined8 *)0x0;
  iStack_8 = -1;
  piStack_38 = *(int **)(lStack_18 + 0x10);
  if ((piStack_38[0xb0] == 9) && (*piStack_38 == 2)) {
    iStack_1c = FUN_1801471a0(lStack_18,&uStack_40,0xffffffff);
    if (iStack_1c == 9) {
      return 9;
    }
    if (iStack_1c != 0) {
      return iStack_1c;
    }
    func_0x00018074608e(uStack_40);
  }
  puStack_48 = (undefined8 *)func_0x0001807466ac(1,0x90);
  piStack_38[0xb0] = 0;
  *puStack_48 = 0;
  if ((iStack_8 != -1) && (*piStack_38 == 2)) {
    *(undefined8 **)(piStack_38 + 0x74) = puStack_48;
    *puStack_48 = piStack_38 + 0x72;
    iStack_1c = FUN_18014fa30(piStack_38 + 0x72,FUN_180147360,iStack_8,0);
  }
  if ((*piStack_38 == 3) &&
     (iVar2 = piStack_38[0x96], iVar1 = func_0x000180148640(), iVar2 != iVar1)) {
    if (piStack_38[0x70] == 0) {
      iStack_1c = -1;
    }
    else {
      uStack_30 = CONCAT44(uStack_30._4_4_,*piStack_10 + 8);
      uStack_28 = func_0x000180746094(*piStack_10 + 8);
      func_0x000180746604(uStack_28,piStack_10,uStack_30 & 0xffffffff);
      auStack_78[0] = 1;
      puStack_68 = puStack_48;
      uStack_60 = uStack_30;
      uStack_58 = uStack_28;
      piStack_70 = piStack_38 + 2;
      pcStack_50 = FUN_180147440;
      FUN_180145da8(**(undefined8 **)(piStack_38 + 0x92),auStack_78);
      iStack_1c = FUN_1801487d4(*(undefined8 *)(piStack_38 + 0x98));
      if (iStack_1c == 0) goto code_r0x000180147115;
      func_0x00018074608e(uStack_28);
    }
  }
  else {
    func_0x00018014847c(&uStack_88,piStack_10,*piStack_10 + 8);
    uStack_30 = uStack_88;
    uStack_28 = uStack_80;
    iVar2 = FUN_18014d494(puStack_48,piStack_38 + 2,&uStack_30,1,FUN_180147440);
    if (iVar2 == 0) {
      iStack_1c = 0;
code_r0x000180147115:
      if (*(longlong *)(piStack_38 + 0xb2) == 0) {
        FUN_180148e5c(*(undefined8 *)(piStack_38 + 0x92),0);
        iStack_1c = piStack_38[0xb0];
      }
      return iStack_1c;
    }
    iStack_1c = 1;
  }
  func_0x00018074608e(puStack_48);
  return iStack_1c;
}

