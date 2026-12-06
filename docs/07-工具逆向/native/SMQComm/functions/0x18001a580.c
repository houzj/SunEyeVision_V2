// rea decompile_all
// name: FUN_18001a580
// address: 0x18001a580
// body: available
// range: 0x18001a580-0x18001a7f2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18001a580(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  char *_Filename;
  char local_28;
  undefined7 uStack_27;
  undefined8 local_18;
  ulonglong local_10;
  
  if (*(longlong *)(param_1 + 0x20) != 0) {
    local_10 = 0xf;
    local_18 = 0;
    local_28 = '\0';
    FUN_180006350(&local_28,param_1 + 0x38,0,0xffffffffffffffff);
    _Filename = &local_28;
    if (0xf < local_10) {
      _Filename = (char *)CONCAT71(uStack_27,local_28);
    }
    iVar2 = _access(_Filename,0);
    if (iVar2 == 0) {
      if (0xf < local_10) {
        operator_delete((void *)CONCAT71(uStack_27,local_28));
      }
      if (*(int *)(param_1 + 0x34) != 0) {
        FUN_180019aa0(0);
        *(undefined4 *)(param_1 + 0x34) = 0;
        return 0;
      }
    }
    else {
      if (0xf < local_10) {
        operator_delete((void *)CONCAT71(uStack_27,local_28));
      }
      local_10 = 0xf;
      local_18 = 0;
      local_28 = '\0';
      FUN_180006350(&local_28,param_1 + 0x58,0,0xffffffffffffffff);
      cVar1 = FUN_180031630(&local_28);
      if (cVar1 == '\0') {
        local_10 = 0xf;
        local_18 = 0;
        local_28 = '\0';
        FUN_180006350(&local_28,param_1 + 0x78,0,0xffffffffffffffff);
        cVar1 = FUN_180031630(&local_28);
        if (cVar1 == '\0') {
          local_10 = 0xf;
          local_18 = 0;
          local_28 = '\0';
          FUN_180006350(&local_28,param_1 + 0x98,0,0xffffffffffffffff);
          cVar1 = FUN_180031630(&local_28);
          if (cVar1 == '\0') {
            uVar3 = FUN_18001aa90(&local_28,param_1 + 0xb8);
            cVar1 = FUN_180031630(uVar3);
            if (cVar1 == '\0') {
              uVar3 = FUN_18001aa90(&local_28,param_1 + 0xd8);
              cVar1 = FUN_180031630(uVar3);
              if (cVar1 == '\0') {
                if (*(int *)(param_1 + 0x30) != *(int *)(param_1 + 0x34)) {
                  FUN_180019aa0();
                  *(undefined4 *)(param_1 + 0x34) = *(undefined4 *)(param_1 + 0x30);
                }
              }
              else if (*(int *)(param_1 + 0x34) != 6) {
                FUN_180019aa0(6);
                *(undefined4 *)(param_1 + 0x34) = 6;
                return 0;
              }
            }
            else if (*(int *)(param_1 + 0x34) != 4) {
              FUN_180019aa0(4);
              *(undefined4 *)(param_1 + 0x34) = 4;
              return 0;
            }
          }
          else if (*(int *)(param_1 + 0x34) != 3) {
            FUN_180019aa0(3);
            *(undefined4 *)(param_1 + 0x34) = 3;
            return 0;
          }
        }
        else if (*(int *)(param_1 + 0x34) != 2) {
          FUN_180019aa0(2);
          *(undefined4 *)(param_1 + 0x34) = 2;
          return 0;
        }
      }
      else if (*(int *)(param_1 + 0x34) != 1) {
        FUN_180019aa0(1);
        *(undefined4 *)(param_1 + 0x34) = 1;
        return 0;
      }
    }
  }
  return 0;
}

