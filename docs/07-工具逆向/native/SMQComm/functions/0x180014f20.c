// rea decompile_all
// name: FUN_180014f20
// address: 0x180014f20
// body: available
// range: 0x180014f20-0x180015159 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180014f20(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  uint uVar1;
  char *pcVar2;
  int iVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  void *_Src;
  uint uVar6;
  size_t _Size;
  char *pcVar7;
  size_t sVar8;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  undefined4 local_60;
  undefined8 local_58;
  undefined8 *local_50;
  size_t local_48;
  void *local_40;
  undefined8 local_38;
  ulonglong local_30;
  
  local_68 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_88;
  uVar1 = *(uint *)(param_2 + 0x40);
  if (uVar1 != 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      pcVar2 = *(char **)(param_2 + 0x38);
      if (*pcVar2 == '\0') {
        sVar8 = 0;
      }
      else {
        sVar8 = 0xffffffffffffffff;
        do {
          sVar8 = sVar8 + 1;
        } while (pcVar2[sVar8] != '\0');
      }
      pcVar7 = pcVar2 + (param_4[2] - (longlong)pcVar2) + sVar8;
      if ((char *)param_4[3] < pcVar7) {
        (**(code **)*param_4)(param_4,pcVar7);
      }
      memmove((void *)(param_4[1] + param_4[2]),pcVar2,sVar8);
      param_4[2] = pcVar7;
      if ((char *)param_4[3] < pcVar7 + 1) {
        (**(code **)*param_4)(param_4);
      }
      *(undefined1 *)(param_4[1] + param_4[2]) = 0x3a;
      param_4[2] = param_4[2] + 1;
      FUN_18001cb90(*(undefined4 *)(param_2 + 0x40),param_4);
    }
    else {
      _Size = 0;
      sVar8 = _Size;
      if (**(char **)(param_2 + 0x38) != '\0') {
        sVar8 = 0xffffffffffffffff;
        do {
          sVar8 = sVar8 + 1;
        } while ((*(char **)(param_2 + 0x38))[sVar8] != '\0');
      }
      local_60 = 0;
      iVar3 = 0x1f;
      if ((uVar1 | 1) != 0) {
        for (; (uVar1 | 1) >> iVar3 == 0; iVar3 = iVar3 + -1) {
        }
      }
      uVar6 = (uint)((iVar3 + 1) * 0x4d1) >> 0xc;
      local_58 = 0;
      local_50 = (undefined8 *)0x0;
      local_48 = 0;
      local_40 = (void *)0x0;
      local_38 = 0;
      FUN_180011300(&local_58,
                    (ulonglong)
                    ((uVar6 - (uVar1 < *(uint *)(&DAT_180045140 + (ulonglong)uVar6 * 4))) + 1) + 1 +
                    sVar8,(longlong *)(param_1 + 8),param_4);
      pcVar2 = *(char **)(param_2 + 0x38);
      if (*pcVar2 != '\0') {
        _Size = 0xffffffffffffffff;
        do {
          _Size = _Size + 1;
        } while (pcVar2[_Size] != '\0');
      }
      pcVar7 = pcVar2 + (param_4[2] - (longlong)pcVar2) + _Size;
      if ((char *)param_4[3] < pcVar7) {
        (**(code **)*param_4)(param_4,pcVar7);
      }
      memmove((void *)(param_4[1] + param_4[2]),pcVar2,_Size);
      param_4[2] = pcVar7;
      if ((char *)param_4[3] < pcVar7 + 1) {
        (**(code **)*param_4)(param_4);
      }
      *(undefined1 *)(param_4[1] + param_4[2]) = 0x3a;
      param_4[2] = param_4[2] + 1;
      FUN_18001cb90(*(undefined4 *)(param_2 + 0x40),param_4);
      _Src = local_40;
      sVar8 = local_48;
      puVar5 = local_50;
      if ((local_48 != 0) && (local_40 != (void *)0x0)) {
        uVar4 = local_50[2] + local_48;
        if ((ulonglong)local_50[3] < uVar4) {
          (**(code **)*local_50)(local_50,uVar4);
        }
        memmove((void *)(puVar5[1] + puVar5[2]),_Src,sVar8);
        puVar5[2] = uVar4;
      }
    }
  }
  return;
}

