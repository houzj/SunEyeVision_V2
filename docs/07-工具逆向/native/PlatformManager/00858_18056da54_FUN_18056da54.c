
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056da54(int param_1,longlong param_2,longlong *param_3)

{
  short sVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 auStack_2f8 [32];
  int *piStack_2d8;
  uint uStack_2c8;
  undefined4 uStack_2c4;
  int aiStack_2c0 [2];
  short sStack_2b8;
  short asStack_2b6 [95];
  undefined4 uStack_1f8;
  undefined1 auStack_1f0 [40];
  undefined1 auStack_1c8 [384];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2f8;
  uVar5 = 0;
  sStack_2b8 = 0;
  func_0x000180746610(asStack_2b6,0,0xbc);
  uStack_2c4 = 0;
  uStack_2c8 = 0;
  uStack_1f8 = 0;
  func_0x000180746610(auStack_1f0,0,0x1a0);
  if ((((param_2 != 0) && (param_1 == 2)) &&
      (iVar2 = FUN_1800889e0(param_2,&sStack_2b8,&uStack_2c4), iVar2 == 0)) &&
     (param_3 != (longlong *)0x0)) {
    func_0x000180746604(auStack_1c8,&sStack_2b8,0xbe);
    sVar1 = sStack_2b8;
    *param_3 = 0;
    if ((sStack_2b8 == 0) || (sStack_2b8 == 1)) {
      iVar2 = 0x2c;
      if (asStack_2b6[0] == 3) {
        iVar2 = 0x4a;
      }
    }
    else if (((sStack_2b8 == 4) || (sStack_2b8 == 3)) || (sStack_2b8 == 5)) {
      iVar2 = 0x56;
    }
    else {
      if (sStack_2b8 != 2) goto code_r0x00018056dc5e;
      iVar2 = 0x90;
    }
    lVar4 = func_0x0001807466ac(0x1f41,iVar2);
    if (lVar4 != 0) {
      uVar7 = uVar5;
      if ((sVar1 == 2) || (sVar1 == 3)) {
        uVar8 = 0x28;
      }
      else {
        uVar8 = 0x1f800 / (ulonglong)(longlong)iVar2;
      }
      do {
        aiStack_2c0[0] = 0;
        piStack_2d8 = aiStack_2c0;
        iVar3 = FUN_18056d63c(uVar7,uVar8,auStack_1f0,iVar2 * (int)uVar7 + lVar4);
        if (iVar3 != 0) goto code_r0x00018056dc42;
        uStack_2c8 = uStack_2c8 + aiStack_2c0[0] / iVar2;
        uVar7 = (ulonglong)uStack_2c8;
      } while ((int)uVar8 == aiStack_2c0[0] / iVar2);
      piStack_2d8 = (int *)CONCAT44(piStack_2d8._4_4_,iVar2 * uStack_2c8);
      uVar5 = FUN_18008b6e0(sStack_2b8,asStack_2b6[0],uStack_2c4,lVar4);
      if (uVar5 != 0) {
        iVar2 = func_0x00018074668e(uVar5);
        lVar6 = FUN_18008b400(iVar2 + 1);
        *param_3 = lVar6;
        if (lVar6 != 0) {
          func_0x0001807466a6(lVar6,uVar5);
        }
      }
code_r0x00018056dc42:
      func_0x00018074608e(lVar4);
      if (uVar5 != 0) {
        func_0x00018074608e(uVar5);
      }
    }
  }
code_r0x00018056dc5e:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2f8);
  return;
}

